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

Function Set-Message {
  Param( [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Message)
  Process { 
    Write-Output $Message
    Write-Debug $Message
  }
}

Function Reset-DAF {
  Param(
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$functionAppName,
    [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable,
    [Parameter(Mandatory = $true)][string]$DAFUrl
  )

  # Updating function app back to deployment automation function
  Set-Message 'Updating function app back to deployment automation function ...'
  $functionAppSettingsHashTable['WEBSITE_RUN_FROM_PACKAGE'] = $DAFUrl
  $functionAppSettingsHashTable['AzureWebJobs.UpdateDeployment.Disabled'] = 'true'
  $functionAppSettingsHashTable['updateFlag'] = 'false'
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
}

Function Set-AppServiceSettings {
  Param(
    [Parameter(Mandatory = $true)][string]$webSiteName,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$dedicatedHostingPlanName,
    [Parameter(Mandatory = $true)][string]$cacheName,
    [Parameter(Mandatory = $true)][string]$keyVaultName,
    [Parameter(Mandatory = $true)][string]$sqlServerName,
    [Parameter(Mandatory = $true)][string]$databaseName
  )

  # Get cache connection string
  Set-Message 'Getting Azure Redis Cache Key'

  $cacheAccessKey = Get-AzRedisCacheKey -ResourceGroupName $resourceGroupName -Name $cacheName

  $cacheConnectionString = "$($cacheName).redis.cache.windows.net:6380,password=$($cacheAccessKey.PrimaryKey),ssl=True,abortConnect=False"

  # Get if present else set secrets in KeyVault
  Set-Message 'Getting Azure Redis Cache Connection from Key Vault'

  $cacheConnectionSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnection'

  if( -not($cacheConnectionSecret)) {
    Set-Message 'Cache connection string not found. Adding the Cache Connection Secret'

    $cacheConnectionSecretString = ConvertTo-SecureString -String $cacheConnectionString -AsPlainText -Force
    
    $cacheConnectionSecret = Set-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnection' -SecretValue $cacheConnectionSecretString
  }

  # Set appsettings, connection strings in App service
  Set-Message 'Getting web app appsettings and connection strings'

  $webSiteSettings = (Get-AzWebApp -Name $webSiteName).SiteConfig
  $webSiteAppSettings = $webSiteSettings.AppSettings
  $webSiteConnectionStrings = $webSiteSettings.ConnectionStrings

  $webSiteAppSettingsHashTable = @{ }
  $webSiteAppSettings | ForEach-Object { $webSiteAppSettingsHashTable.Add($_.Name, $_.Value) }

  $webSiteAppSettingsHashTable['DistributedCacheEnabled'] = 'true';

  $webSiteConnectionStringsHashTable = @{ }
 
  $webSiteConnectionStrings | ForEach-Object { $webSiteConnectionStringsHashTable += @{ $_.Name = @{ Type=$_.Type.ToString();Value=$_.ConnectionString} } }
  $webSiteConnectionStringsHashTable['CacheConnectionString'] = @{Type='Custom';Value= $cacheConnectionSecret.Id} 

  Set-Message 'Setting web app settings and connection strings'

  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName -AppSettings $webSiteAppSettingsHashTable -ConnectionStrings $webSiteConnectionStringsHashTable

  $message = "Set appsettings " + $webSiteAppName + " with configurations for " + $cacheName + " in RG " + $resourceGroupName 
  Set-Message $message

  # Scale out app service
  Set-Message 'Scaling out the web app'

  Set-AzAppServicePlan -NumberofWorkers 3 -Name $dedicatedHostingPlanName -ResourceGroupName $resourceGroupName

  # Optional Configurations

  # Scale up app service
  Set-Message 'Scaling up the web app'

  Set-AzAppServicePlan -Name $dedicatedHostingPlanName -ResourceGroupName $resourceGroupName -Tier "PremiumV3" -WorkerSize "Large"

  # Scale up DB
  Set-Message 'Scaling up the DB'

  Set-AzSqlDatabase -ResourceGroupName $resourceGroupName -DatabaseName $databaseName -ServerName $sqlServerName -Edition "Standard" -RequestedServiceObjectiveName "S6"
}

Function Add-RedisCache {
  Param(
    [Parameter(Mandatory = $true)][string]$webSiteName,
    [Parameter(Mandatory = $true)][string]$resourceGroupName
  )
  
  # To keep the name similar to ARM deployment
  Set-Message 'Setting name of Redis cache'

  $cacheGuid = [guid]::NewGuid().ToString('N').subString(0, 13)
  $cacheName = ($webSiteName.subString(0, [System.Math]::Min(16, $webSiteName.Length))) + "-redis-" + $cacheGuid.ToString()

  # Get resources location to connect with the cache 
  Set-Message 'Getting resource group location'

  $cacheLocation = (Get-AzResourceGroup -Name $resourceGroupName).Location

  # Deploy Redis cache
  Set-Message 'Deploying Redis Cache'

  $cacheDeployment = New-AzRedisCache -ResourceGroupName $resourceGroupName -Name $cacheName -Location $cacheLocation -Sku "Standard" -Size "C1"
  
  $message = "Redis deployed. ProvisioningState: " + $cacheDeployment.ProvisioningState
  Set-Message $message
}

Function MainFunction  {
  
  Set-Message -Message 'Enabling scale out with existing Microsoft Community Training portal ...'

  $MaxRunsForEnablingScaleOut = 3
  $DAFUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/DeploymentAutomationFunction.zip"

  Set-Message -Message 'Validating environment variables ...'
  $ResourceGroupName = Get-ValidateParameter -Variable $env:ResourceGroupName
  $storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
  $webSiteName = Get-ValidateParameter -Variable $env:websiteName
  $deploymentId = Get-ValidateParameter -Variable $env:deploymentId
  $keyVaultName = Get-ValidateParameter -Variable $env:keyVaultName

  $sqlServerName = Get-ValidateParameter -Variable $env:sqlServerName
  $databaseName = Get-ValidateParameter -Variable $env:databaseName

  # Getting function app configuration settings
  Set-Message 'Getting function app configuration settings ...'
  $functionApp = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -notmatch '-tfa-' })[0]
  $functionAppName = $functionApp.Name
  $functionAppSettingsList = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings
  $functionAppSettingsHashTable = @{}
  $functionAppSettingsList | ForEach-Object { $functionAppSettingsHashTable.Add($_.Name, $_.Value) }

  # Get storage account and context
  $storageAccount = Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $storageAccountName
  $storageAccountContext = $storageAccount.Context

  # Get storage table for retry state
  $scriptStatsTableName = 'DeploymentScriptsRuns'
  $scriptStatsTable = (Get-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName -ErrorAction SilentlyContinue).CloudTable
  if (!$scriptStatsTable) {
    $scriptStatsTable = (New-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName).CloudTable
  }

  $statsPartitionKey = "ScaleOutMigration"
  $statsRowKey = $deploymentId.ToString()

  # Validate number of retries
  $statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
  if (!$statsRow) {
    Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
    Write-Output "Number of runs : 1"
  }
  else {
    Write-Output "Number of runs completed : $($statsRow.Runs)"
    if ($statsRow.Runs -ge $MaxRunsForEnablingScaleOut) {
      Set-Message 'Already done with maximum allowed script runs ...'
      Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
      Throw 'Exception! Already done with maximum allowed script runs.'
    }
    else {
      $statsRow.Runs = $statsRow.Runs + 1
      $statsRow | Update-AzTableRow -Table $scriptStatsTable
    }
  }

  Set-Message 'Getting Hosting Plan Name'
  $dedicatedHostingPlan = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Web/serverFarms"-ExpandProperties | Where-Object { $_.Kind -ne "functionapp" })[0]
  
  Set-Message 'Getting existing redis caches'
  $redisCaches = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Cache/Redis" -ExpandProperties | Where-Object { $_.Name -match '-redis-' })
  
  if (-not($redisCaches)) {
    Set-Message 'Redis Cache is not configured on this deployment. Deploying'
  
    Add-RedisCache -webSiteName $webSiteName -resourceGroupName $ResourceGroupName
  }
  
  $redisCaches = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Cache/Redis" -ExpandProperties | Where-Object { $_.Name -match '-redis-' })
  $cacheName = $redisCaches[0].Name
  
  while ((Get-AzRedisCache -Name $cacheName).ProvisioningState -eq "Creating") {
    Set-Message 'Redis cache is being deployed. Start sleep for 15 minutes'
  
    Start-Sleep -Seconds 900
  }
  
  if ((Get-AzRedisCache -Name $cacheName).ProvisioningState -eq "Succeeded") {
    Set-Message 'Redis cache provisioned. Refreshing app settings of app service'
  
    Set-AppServiceSettings -websiteName $webSiteName -resourceGroupName $ResourceGroupName -dedicatedHostingPlanName $dedicatedHostingPlan.Name -cacheName $cacheName -keyVaultName $keyVaultName -sqlServerName $sqlServerName -databaseName $databaseName
  }
  else {
    Set-Message 'Error!! Redis cache not provisioned successfully'
  }

  Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
}

# Setting default action preferences
$ErrorActionPreference = 'Stop'
$DebugPreference = 'Continue'

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job

MainFunction

