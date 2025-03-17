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
    Write-Output "DisableAutoScaling:: $Message"
  }
}

Function Disable-Function {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable
  )

  Write-Log 'Disabling function ...'

  $functionAppSettingsHashTable['AzureWebJobs.DisableAutoScaling.Disabled'] = 'true'
  $functionAppSettingsHashTable['EnableAutoScalingAllowed'] = 'false'
  $functionAppSettingsHashTable['disableAutoScaleRunId'] = ''
  Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable

  Write-Log 'Function Disabled.'
}

Function Update-AppSettings {
  Param(
    [Parameter(Mandatory = $true)]$webApp,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$keyVaultName
  )

  # Disable latest version of the cache connection string secret
  $cacheKVEntry = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString'
  if ($cacheKVEntry) {
    Update-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString' -Enable $false
    Write-Log 'Disabled redis connection string secret in key vault'
  }

  $webSiteSettings = $webApp.SiteConfig
  $webSiteAppSettings = $webSiteSettings.AppSettings

  $webSiteAppSettingsHashTable = @{ }
  $webAppConnectionStringsHashTable = @{ }
  $webSiteAppSettings | ForEach-Object { $webSiteAppSettingsHashTable.Add($_.Name, $_.Value) }
  $webApp.SiteConfig.ConnectionStrings | ForEach-Object { $webAppConnectionStringsHashTable[$_.Name] = @{ Type = ($_.Type | Out-String).ToUpper(); Value = $_.ConnectionString } }

  $webSiteAppSettingsHashTable['DistributedCacheEnabled'] = 'False';
  $webAppConnectionStringsHashTable.Remove('CacheConnectionString')

  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webApp.Name -AppSettings $webSiteAppSettingsHashTable -ConnectionStrings $webAppConnectionStringsHashTable

  Write-Log "App setting updated with Auto scale disabled configuration."
}

Function Update-RunCount {
  Param(
    [Parameter(Mandatory = $true)][string]$disableAutoScaleRunId,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable
  )

  $MaxRunCount = 3
  $storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
  $storageAccount = Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $storageAccountName

  # Get storage table for retry state
  $scriptStatsTableName = 'DeploymentScriptsRuns'
  $scriptStatsTable = (Get-AzStorageTable -Context $storageAccount.Context -Name $scriptStatsTableName -ErrorAction SilentlyContinue).CloudTable
  if (!$scriptStatsTable) {
    $scriptStatsTable = (New-AzStorageTable -Context $storageAccount.Context -Name $scriptStatsTableName).CloudTable
  }

  $statsPartitionKey = "DisableAutoScaling"
  $statsRowKey = $disableAutoScaleRunId.ToString()

  # Validate number of retries
  $statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
  if (!$statsRow) {
    Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
    Write-Log "Triggering run number : 1"
  }
  else {
    Write-Log "Number of runs completed : $($statsRow.Runs)"
    if ($statsRow.Runs -ge $MaxRunCount) {
      Disable-Function -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable
      Throw 'Maximum allowed runs exhausted.'
    }
    else {
      $statsRow.Runs = $statsRow.Runs + 1
      $statsRow | Update-AzTableRow -Table $scriptStatsTable
    }
  }
}

Function Add-TaskRunId {
  Param(
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable,
    [Parameter(Mandatory = $true)][string]$disableAutoScaleRunId
  )

  Write-Log 'Adding disableAutoScaleRunId to the Application settings ...'

  $functionAppSettingsHashTable['disableAutoScaleRunId'] = $disableAutoScaleRunId
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
}

Function Remove-RedisInstance {
  Param(
    [Parameter(Mandatory = $true)]$webApp,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$keyVaultName
  )

  $cacheInstance = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Cache/Redis")
  
  if ($cacheInstance) {
    Write-Log 'Redis instance found. Trying to delete.'
  
    $cacheDeleted = Remove-AzRedisCache -ResourceGroupName $resourceGroupName -Name $cacheInstance.Name -Force -PassThru

    if (-not $cacheDeleted) {
      Throw "Failed to delete the redis cache server. "
    }

    Write-Log 'Redis deletion triggered.'
  }
}

Function DisableScaling {
  
  Write-Log -Message 'Disable scale out for the MCT portal.'

  $ResourceGroupName = Get-ValidateParameter -Variable $env:ResourceGroupName
  $webSiteName = Get-ValidateParameter -Variable $env:websiteName
  $keyVaultName = Get-ValidateParameter -Variable $env:keyVaultName

  $webApp = Get-AzWebApp -Name $webSiteName

  $functionApp = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -notmatch '-tfa-' })[0]
  $functionAppName = $functionApp.Name
  $functionAppSettingsList = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings
  $functionAppSettings = @{}
  $functionAppSettingsList | ForEach-Object { $functionAppSettings.Add($_.Name, $_.Value) }

  $cacheEnabled = $webApp.SiteConfig.AppSettings | Where-Object Name -eq 'DistributedCacheEnabled'

  ## $false and $true are predefined powershell literals
  ## they can match with the string 'true' or 'false' in any case
  ## for instance 'FaLsE' -eq $false still evaluates to true
  if ((-not $cacheEnabled) -or ($cacheEnabled -eq $false)) {
    Write-Log "Auto scaling is already disabled. Skipping."
    Disable-Function -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings
    Throw "Auto scaling is already disabled."
  }


  $disableAutoScaleRunId = ($functionAppSettingsList | Where-Object Name -eq 'disableAutoScaleRunId').Value
  If ([string]::IsNullOrEmpty($disableAutoScaleRunId)) { 
    $disableAutoScaleRunId = [guid]::NewGuid() 
    Add-TaskRunId -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings -disableAutoScaleRunId $disableAutoScaleRunId.ToString()
  }

  Update-RunCount -disableAutoScaleRunId $disableAutoScaleRunId -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings

  Remove-RedisInstance -webApp $webApp -resourceGroupName $ResourceGroupName -keyVaultName $keyVaultName

  #Remove the auto scaling policy configured.
  $scalingPolicy = Get-AzAutoscaleSetting -ResourceGroup $ResourceGroupName
  if ($scalingPolicy) {
    Remove-AzAutoScaleSetting -ResourceGroupName $ResourceGroupName -name $scalingPolicy[0].Name
    Write-Log "Removed auto scaling policy for the deployment."
  }
  
  Update-AppSettings -webApp $webApp -resourceGroupName $ResourceGroupName -keyVaultName $keyVaultName

  #scale in the instance count if there are more than one instances for the app service.
  $instances = Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType Microsoft.Web/sites/instances -Name $webSiteName -ApiVersion 2016-03-01
  if (($instances | Measure-Object).Count -gt 1) {
    Write-Log "Scaling in the web app."
    $dedicatedHostingPlan = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Web/serverFarms"-ExpandProperties | Where-Object { $_.Kind -ne "functionapp" })[0]
    Set-AzAppServicePlan -NumberofWorkers 1 -Name $dedicatedHostingPlan.Name -ResourceGroupName $resourceGroupName
    Write-Log "App service scale in completed."
  }

  Disable-Function -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettings
}

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job

DisableScaling

