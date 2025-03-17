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

Function Set-TFAAppSettings {
  Param(
    [Parameter(Mandatory = $true)][string]$taskFunctionAppName,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$dedicatedHostingPlanName,
    [Parameter(Mandatory = $true)][string]$storageAccountName,
    [Parameter(Mandatory = $true)][string]$keyVaultName,
    [Parameter(Mandatory = $true)][string]$appInsightsName,
    [Parameter(Mandatory = $true)][string]$subscriptionId,
    [Parameter(Mandatory = $true)][string]$mediaServiceAccountName
  )

  $taskFunctionPackageUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/TaskAutomationFunction.zip"

  # Remove the consumption plan if present
  $consumptionHostingPlan = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Web/serverFarms"-ExpandProperties | Where-Object { $_.Kind -eq "functionapp" })

  if (($consumptionHostingPlan)) {
    # Set the dedicated plan for the function app
    Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $taskFunctionAppName -AppServicePlan $dedicatedHostingPlanName

    Remove-AzAppServicePlan -ResourceGroupName $resourceGroupName -Name $consumptionHostingPlan[0].Name -Force
  }

  # Set properties of Function App
  $taskFunctionApp = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object Name -eq $taskFunctionAppName)[0]

  $taskFunctionApp.Properties.SiteConfig = @{ 'AlwaysOn' = $true ; 'Use32BitWorkerProcess' = $false; 'Http20Enabled' = $true }
  $taskFunctionApp.Properties.HttpsOnly = $true
  $taskFunctionApp | Set-AzResource -Force

  # Set access policies in KeyVault and appsettings, connection strings in Function App
  $keyVault = Get-AzKeyVault -VaultName $keyVaultName

  $MlxStorageSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'MlxStorage'
  $MlxContainerSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'MlxContainer'

  Set-AzKeyVaultAccessPolicy -VaultName $keyVaultName -ObjectId $taskFunctionApp.Identity.PrincipalId -PermissionsToSecrets get -PermissionsToCertificates get, list -BypassObjectIdValidation

  $taskFunctionAppSettings = (Get-AzWebApp -Name $taskFunctionAppName).SiteConfig.AppSettings
  $taskFunctionAppSettingsHashTable = @{ }
  $taskFunctionAppSettingsHashTableNew = @{ }
  $taskFunctionAppSettings | ForEach-Object { $taskFunctionAppSettingsHashTable.Add($_.Name, $_.Value) }

  $taskFunctionAppSettingsHashTableNew['AzureWebJobsStorage'] = "@Microsoft.KeyVault(SecretUri=$($MlxStorageSecret.Id))"
  $taskFunctionAppSettingsHashTableNew['AzureWebJobsDashboard'] = "@Microsoft.KeyVault(SecretUri=$($MlxStorageSecret.Id))"
  $taskFunctionAppSettingsHashTableNew['KeyVaultBaseUrl'] = $keyVault.VaultUri
  $taskFunctionAppSettingsHashTableNew['ResourceGroupName'] = $ResourceGroupName
  $taskFunctionAppSettingsHashTableNew['SubscriptionId'] = $subscriptionId
  $taskFunctionAppSettingsHashTableNew['MediaServicesAccountName'] = $mediaServiceAccountName
  $taskFunctionAppSettingsHashTableNew['MlxStorageConnectionString'] = $MlxStorageSecret.Id
  $taskFunctionAppSettingsHashTableNew['APPINSIGHTS_INSTRUMENTATIONKEY'] = $taskFunctionAppSettingsHashTable['APPINSIGHTS_INSTRUMENTATIONKEY']
  $taskFunctionAppSettingsHashTableNew['AppInsightsInstrumentationKey'] = $taskFunctionAppSettingsHashTable['APPINSIGHTS_INSTRUMENTATIONKEY']
  $taskFunctionAppSettingsHashTableNew['WEBSITE_RUN_FROM_PACKAGE'] = $taskFunctionPackageUrl

  if (($taskFunctionAppSettingsHashTable['WEBSITE_CONTENTAZUREFILECONNECTIONSTRING'])) {
    $taskFunctionAppSettingsHashTableNew['WEBSITE_CONTENTAZUREFILECONNECTIONSTRING'] = $taskFunctionAppSettingsHashTable['WEBSITE_CONTENTAZUREFILECONNECTIONSTRING']
    $taskFunctionAppSettingsHashTableNew['WEBSITE_CONTENTSHARE'] = $taskFunctionAppSettingsHashTable['WEBSITE_CONTENTSHARE']
  }

  $taskFunctionAppSettingsHashTableNew['FUNCTIONS_EXTENSION_VERSION'] = $taskFunctionAppSettingsHashTable['FUNCTIONS_EXTENSION_VERSION']
  $taskFunctionAppSettingsHashTableNew['FUNCTIONS_WORKER_RUNTIME'] = $taskFunctionAppSettingsHashTable['FUNCTIONS_WORKER_RUNTIME']

  $taskFunctionConnectionStringHashTable = @{MlxContainer = @{Type = 'Custom'; Value = $MlxContainerSecret.Id } }

  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $taskFunctionAppName -AppSettings $taskFunctionAppSettingsHashTableNew -ConnectionString $taskFunctionConnectionStringHashTable
  Restart-AzFunctionApp -Name $taskFunctionAppName -ResourceGroupName $resourceGroupName -Force

  $message = "Refreshed " + $taskFunctionAppName + " in RG " + $resourceGroupName 
  Set-Message -Message $message
}

Function Add-TasksFunctionApp {
  Param(
    [Parameter(Mandatory = $true)][string]$webSiteName,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$dedicatedHostingPlanName,
    [Parameter(Mandatory = $true)][string]$storageAccountName,
    [Parameter(Mandatory = $true)][string]$keyVaultName,
    [Parameter(Mandatory = $true)][string]$appInsightsName,
    [Parameter(Mandatory = $true)][string]$subscriptionId,
    [Parameter(Mandatory = $true)][string]$mediaServiceAccountName
  )
  
  # To keep the name similar to ARM deployment
  $tfaGuid = [guid]::NewGuid().ToString('N').subString(0, 13)
  $taskFunctionAppName = ($webSiteName.subString(0, [System.Math]::Min(16, $webSiteName.Length))) + "-tfa-" + $tfaGuid.ToString()

  # Deploy Function App  
  $taskFunctionDeployment = New-AzFunctionApp -Name $taskFunctionAppName -PlanName $dedicatedHostingPlanName -ResourceGroupName $ResourceGroupName -Runtime dotnet -StorageAccount $storageAccountName -ApplicationInsightsName $appInsightsName -FunctionsVersion 3 -IdentityType SystemAssigned
  
  $message = "TaskFunctionApp deployed. ProvisioningState: " + $taskFunctionDeployment.ProvisioningState
  Set-Message -Message $message
  
  Set-TFAAppSettings -taskFunctionAppName $taskFunctionAppName -resourceGroupName $ResourceGroupName -dedicatedHostingPlanName $dedicatedHostingPlanName -storageAccountName $storageAccountName -keyVaultName $keyVaultName -appInsightsName $appInsightsName -subscriptionId $subscriptionId -mediaServiceAccountName $mediaServiceAccountName
}

# Setting default action preferences
$ErrorActionPreference = 'Stop'
$DebugPreference = 'Continue'

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job

Set-Message -Message 'Integrating Task Function App with existing Microsoft Community Training portal ...'

$MaxRunsForTFAMigrationScript = 3
$DAFUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/DeploymentAutomationFunction.zip"

Set-Message -Message 'Validating environment variables ...'
$ResourceGroupName = Get-ValidateParameter -Variable $env:ResourceGroupName
$storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
$webSiteName = Get-ValidateParameter -Variable $env:websiteName
$deploymentId = Get-ValidateParameter -Variable $env:deploymentId
$keyVaultName = Get-ValidateParameter -Variable $env:keyVaultName
$appInsightsName = Get-ValidateParameter -Variable $env:appInsightsName
$subscriptionId = Get-ValidateParameter -Variable $env:SubscriptionId
$mediaServiceAccountName = Get-ValidateParameter -Variable $env:mediaServicesAccountName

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

$statsPartitionKey = "TFAMigration"
$statsRowKey = $deploymentId.ToString()

# Validate number of retries
$statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
if (!$statsRow) {
  Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
  Write-Output "Number of runs : 1"
}
else {
  Write-Output "Number of runs completed : $($statsRow.Runs)"
  if ($statsRow.Runs -ge $MaxRunsForTFAMigrationScript) {
    Set-Message 'Already done with maximum allowed script runs ...'
    Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
    Throw 'Exception! Already done with maximum allowed script runs.'
  }
  else {
    $statsRow.Runs = $statsRow.Runs + 1
    $statsRow | Update-AzTableRow -Table $scriptStatsTable
  }
}

$functionApp = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -match '-tfa-' })
$dedicatedHostingPlan = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Web/serverFarms"-ExpandProperties | Where-Object { $_.Kind -ne "functionapp" })[0]

if (-not($functionApp)) {
  Add-TasksFunctionApp -webSiteName $webSiteName -resourceGroupName $ResourceGroupName -dedicatedHostingPlanName $dedicatedHostingPlan.Name -storageAccountName $storageAccountName -keyVaultName $keyVaultName -appInsightsName $appInsightsName
  Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
}
else {
  Set-Message 'TaskFunctionApp is already configured on this deployment ... Refreshing settings'

  $taskFunctionAppName = $functionApp[0].Name
  Set-TFAAppSettings -taskFunctionAppName $taskFunctionAppName -resourceGroupName $ResourceGroupName -dedicatedHostingPlanName $dedicatedHostingPlan.Name -storageAccountName $storageAccountName -keyVaultName $keyVaultName -appInsightsName $appInsightsName -subscriptionId $subscriptionId -mediaServiceAccountName $mediaServiceAccountName

  Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
}