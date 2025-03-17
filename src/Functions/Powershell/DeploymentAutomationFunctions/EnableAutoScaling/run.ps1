# Input bindings are passed in via param block.
param($Timer)
# Get the current universal time in the default string format
$currentUTCtime = (Get-Date).ToUniversalTime()
# The 'IsPastDue' porperty is 'true' when the current function invocation is later than scheduled.
if ($Timer.IsPastDue) {
  Write-Host "PowerShell timer is running late!"
}
# Write an information log with the current time.
Write-Host "PowerShell timer trigger function ran! TIME: $currentUTCtime"

Function Get-ValidateParameter {
  Param(
    [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Variable
  )

  Process { $Variable }
}

Function Write-Log {
  Param( [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Message)
  Process { 
    Write-Output "EnableAutoScaling:: $Message"
  }
}

Function Disable-Function {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable
  )

  Write-Log 'Disabling function ...'

  $functionAppSettingsHashTable['AzureWebJobs.EnableAutoScaling.Disabled'] = 'true'
  $functionAppSettingsHashTable['enableScalingRunId'] = ''
  Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable

  Write-Log 'Function Disabled.'
}

Function Update-AppSettings {
  Param(
    [Parameter(Mandatory = $true)]$webApp,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$redisName,
    [Parameter(Mandatory = $true)][string]$keyVaultName
  )

  $redisAccessKey = Get-AzRedisCacheKey -ResourceGroupName $resourceGroupName -Name $redisName

  $redisConnectionString = "$($redisName).redis.cache.windows.net:6380,password=$($redisAccessKey.PrimaryKey),ssl=True,abortConnect=False"

  $redisKVEntry = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString'
  
  ## Key vault secrets are protected by soft delete and purge protection, meaning
  ## once deleted, it will move to soft delete state and will only be automatically
  ## purged after the retention period (90d). In the meanwhile, no new secret can be created
  ## with same name. Hence, we should be only disabling the secrets and creating new versions
  if ($redisKVEntry) {
    Write-Log "Disabling current version of redis connection string secret"
    Update-AzKeyVaultSecret -VaultName $keyVaultName -Name "CacheConnectionString" -Enable $false
  }

  Write-Log 'Updating redis connection string secret in key vault'

  $redisConnectionVal = ConvertTo-SecureString -String $redisConnectionString -AsPlainText -Force
  $redisKVEntry = Set-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString' -SecretValue $redisConnectionVal

  $webSiteSettings = $webApp.SiteConfig
  $webSiteAppSettings = $webSiteSettings.AppSettings  

  $webSiteAppSettingsHashTable = @{ }
  $webAppConnectionStringsHashTable = @{ }
  $webSiteAppSettings | ForEach-Object { $webSiteAppSettingsHashTable.Add($_.Name, $_.Value) }
  $webApp.SiteConfig.ConnectionStrings | ForEach-Object { $webAppConnectionStringsHashTable[$_.Name] = @{ Type = ($_.Type | Out-String).ToUpper(); Value = $_.ConnectionString } }

  $webSiteAppSettingsHashTable['DistributedCacheEnabled'] = 'True';
  $webAppConnectionStringsHashTable['CacheConnectionString'] = @{ Type = 'Custom'; Value = $redisKVEntry.Id }


  Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $webApp.Name -AppSettings $webSiteAppSettingsHashTable -ConnectionStrings $webAppConnectionStringsHashTable

  Write-Log "Updated App Settings with Redis configuration"
}

Function Update-RunCount {
  Param(
    [Parameter(Mandatory = $true)][string]$enableScalingRunId,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable
  )

  $MaxRunsForEnablingScaleOut = 3
  $storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
  $storageAccount = Get-AzStorageAccount -ResourceGroupName $resourceGroupName -Name $storageAccountName

  # Get storage table for retry state
  $scriptStatsTableName = 'DeploymentScriptsRuns'
  $scriptStatsTable = (Get-AzStorageTable -Context $storageAccount.Context -Name $scriptStatsTableName -ErrorAction SilentlyContinue).CloudTable
  if (!$scriptStatsTable) {
    $scriptStatsTable = (New-AzStorageTable -Context $storageAccount.Context -Name $scriptStatsTableName).CloudTable
  }

  $statsPartitionKey = "EnableAutoScaling"
  $statsRowKey = $enableScalingRunId.ToString()

  # Validate number of retries
  $statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
  if (!$statsRow) {
    Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
    Write-Log "Triggering run number : 1"
  }
  else {
    Write-Log "Number of runs completed : $($statsRow.Runs)"
    if ($statsRow.Runs -ge $MaxRunsForEnablingScaleOut) {
      Disable-Function -resourceGroupName $resourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable
      Throw 'Maximum allowed runs exhausted.'
    }
    else {
      $statsRow.Runs = $statsRow.Runs + 1
      $statsRow | Update-AzTableRow -Table $scriptStatsTable
    }
  }
}

Function Add-RedisInstance {
  Param(
    [Parameter(Mandatory = $true)][string]$websiteName,
    [Parameter(Mandatory = $true)][string]$resourceGroupName
  )
  
  $cacheName = ($websiteName.subString(0, [System.Math]::Min(16, $websiteName.Length))) + "-" + [guid]::NewGuid().ToString('N')

  $region = (Get-AzResourceGroup -Name $resourceGroupName).Location

  $cacheDeployment = New-AzRedisCache -ResourceGroupName $resourceGroupName -Name $cacheName -Location $region -Sku "Standard" -Size "C1"
  
  $message = "Redis deployed. ProvisioningState: " + $cacheDeployment.ProvisioningState
  Write-Log $message
}

Function Add-DeploymentId {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettings,
    [Parameter(Mandatory = $true)][string]$enableScalingRunId
  )

  Write-Log 'Adding enableScalingRunId to the Application settings ...'

  $functionAppSettings['enableScalingRunId'] = $enableScalingRunId
  Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $functionAppName -AppSettings $functionAppSettings
}

Function Add-CacheServer {
  Param(
    [Parameter(Mandatory = $true)]$webApp,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$keyVaultName
  )

  $cacheInstance = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Cache/Redis" -ExpandProperties)
  
  if (-not($cacheInstance)) {
    Write-Log 'Cache not configured. Creating cache resource.'
	
    Write-Log "Details of the web app"
    $webApp | Format-List * -force
    Add-RedisInstance -websiteName $webApp.Name -resourceGroupName $resourceGroupName
  }
  
  $redisCaches = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Cache/Redis" -ExpandProperties)
  $cacheName = $redisCaches[0].Name
  
  while ((Get-AzRedisCache -Name $cacheName).ProvisioningState -eq "Creating") {
    Write-Log 'Wait for 2 mins for redis cache to come up.'
  
    Start-Sleep -Seconds 120
  }
  
  if ((Get-AzRedisCache -Name $cacheName).ProvisioningState -eq "Succeeded") {
    Write-Log 'Redis cache created successfully.'
  
    Update-AppSettings -webApp $webApp -resourceGroupName $resourceGroupName -redisName $cacheName -keyVaultName $keyVaultName
  }
  else {
    Throw 'Redis cache creation failed.'
  }
}

Function Add-AutoScalingPolicy {
  Param(
    [Parameter(Mandatory = $true)]$webApp,
    [Parameter(Mandatory = $true)][string]$resourceGroupName
  )

  # Create an autoscale rule to increase the number of instances by 1 when the average CPU load over a 5-minute window
  # is greater than 80%
  $ruleScaleOut = New-AzAutoscaleRule `
    -MetricName "CpuPercentage" `
    -MetricResourceId $webApp.ServerFarmId  `
    -TimeGrain 00:01:00 `
    -MetricStatistic "Average" `
    -TimeWindow 00:05:00 `
    -Operator "GreaterThan" `
    -Threshold 80 `
    -ScaleActionDirection "Increase" `
    -ScaleActionScaleType "ChangeCount" `
    -ScaleActionValue 1 `
    -ScaleActionCooldown 00:10:00

  # Create an autoscale rule to decrease the number of instances by 1 when the average CPU load over a 5-minute window
  # is less than 30%
  $ruleScaleIn = New-AzAutoscaleRule `
    -MetricName "CpuPercentage" `
    -MetricResourceId $webApp.ServerFarmId  `
    -Operator "LessThan" `
    -MetricStatistic "Average" `
    -Threshold 30 `
    -TimeGrain 00:01:00 `
    -TimeWindow 00:05:00 `
    -ScaleActionCooldown 00:10:00 `
    -ScaleActionDirection "Decrease" `
    -ScaleActionScaleType "ChangeCount" `
    -ScaleActionValue 1

  $scaleProfile = New-AzAutoscaleProfile `
    -DefaultCapacity 1  `
    -MaximumCapacity 5 `
    -MinimumCapacity 1 `
    -Rule $ruleScaleOut, $ruleScaleIn `
    -Name "MCTScaleProfile"

  # Apply the autoscale profile to the virtual machine scale set
  Add-AzAutoscaleSetting `
    -Location $webApp.Location `
    -Name "MCTAutoScaling" `
    -ResourceGroup $resourceGroupName `
    -TargetResourceId $webApp.ServerFarmId `
    -AutoscaleProfile $scaleProfile
}

Function EnableScaling {
  
  Write-Log -Message 'Enabling scale out with existing Microsoft Community Training portal ...'

  $resourceGroupName = Get-ValidateParameter -Variable $env:ResourceGroupName
  $webSiteName = Get-ValidateParameter -Variable $env:websiteName
  $keyVaultName = Get-ValidateParameter -Variable $env:keyVaultName

  Write-Log "Validated resource group, website and key vault name"

  $webApp = Get-AzWebApp -ResourceGroupName $resourceGroupName -Name $webSiteName

  $functionApp = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -notmatch '-tfa-' })[0]
  $functionAppName = $functionApp.Name
  $functionAppSettingsList = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings
  $functionAppSettings = @{}
  $functionAppSettingsList | ForEach-Object { $functionAppSettings.Add($_.Name, $_.Value) }
  
  $cacheEnabled = $webApp.SiteConfig.AppSettings | Where-Object Name -eq 'DistributedCacheEnabled'

  ## $false and $true are predefined powershell literals
  ## they can match with the string 'true' or 'false' in any case
  ## for instance 'FaLsE' -eq $false still evaluates to true
  if ($cacheEnabled -and $cacheEnabled.Value -eq $true) {
    Write-Log "Auto scaling is already enabled. Skipping."
    
    Disable-Function -resourceGroupName $resourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings
    
    Throw "Auto scaling is already enabled."
  }
  
  $EnableAutoScalingAllowed = $functionAppSettings['EnableAutoScalingAllowed']
  
  if ($EnableAutoScalingAllowed -eq $true) {
    Write-Log "EnableAutoScalingAllowed flag is set to True, enabling Auto scaling."
	
    $enableScalingRunId = ($functionAppSettingsList | Where-Object Name -eq 'enableScalingRunId').Value 
    If ([string]::IsNullOrEmpty($enableScalingRunId)) { 
      $enableScalingRunId = [guid]::NewGuid() 
      Add-DeploymentId -resourceGroupName $resourceGroupName -functionAppName $functionAppName -functionAppSettings $functionAppSettings -enableScalingRunId $enableScalingRunId.ToString()
    }

    Update-RunCount -enableScalingRunId $enableScalingRunId -resourceGroupName $resourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings

    Add-CacheServer -webApp $webApp -resourceGroupName $resourceGroupName -keyVaultName $keyVaultName

    $scalingPolicy = Get-AzAutoscaleSetting -ResourceGroup $resourceGroupName
    if ($scalingPolicy -and $scalingPolicy.Enabled) {
      Write-Log "Auto scaling already enabled skipping."
    }
    else {
      # remove existing scaling policy and create a fresh one.
      if ($scalingPolicy) {
        Remove-AzAutoScaleSetting -ResourceGroupName $ResourceGroupName -name $scalingPolicy[0].Name
        Write-Log "Removed auto scaling policy for the deployment."
      }
      Add-AutoScalingPolicy -webApp $webApp -resourceGroupName $resourceGroupName
    }
  }
  else {
    Write-Log "EnableAutoScalingAllowed flag is set to False, auto scaling cannot proceed."
  }
  
  Disable-Function -resourceGroupName $resourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings
}

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job

EnableScaling