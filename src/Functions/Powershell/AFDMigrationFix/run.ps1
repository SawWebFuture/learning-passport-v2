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

# Setting default action preferences
$ErrorActionPreference = 'Stop'
$DebugPreference = 'Continue'

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job

Set-Message -Message 'Fixing migrated Azure Front Door resource ...'

$MaxRunsForAFDMigrationFixScript = 3
$DAFUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/DeploymentAutomationFunction.zip"

Set-Message -Message 'Validating environment variables ...'
$ResourceGroupName = Get-ValidateParameter -Variable $env:ResourceGroupName
$storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
$webSiteName = Get-ValidateParameter -Variable $env:websiteName
$deploymentId = Get-ValidateParameter -Variable $env:deploymentId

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

$statsPartitionKey = "AFDMigrationFix"
$statsRowKey = $deploymentId.ToString()

# Validate number of retries
$statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
if (!$statsRow) {
  Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
  Write-Output "Number of runs : 1"
}
else {
  Write-Output "Number of runs completed : $($statsRow.Runs)"
  if ($statsRow.Runs -ge $MaxRunsForAFDMigrationFixScript) {
    Set-Message 'Already done with maximum allowed script runs ...'
    Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
    Throw 'Exception! Already done with maximum allowed script runs.'
  }
  else {
    $statsRow.Runs = $statsRow.Runs + 1
    $statsRow | Update-AzTableRow -Table $scriptStatsTable
  }
}

# Getting app service configuration settings
Set-Message 'Getting app service configuration settings ...'
$ProductionApp = (Get-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName)
$appSettingsList = $ProductionApp.SiteConfig.AppSettings
$appSettingsHashTable = @{}
$appSettingsList | ForEach-Object { $appSettingsHashTable.Add($_.Name, $_.Value) }

If (!($appSettingsHashTable.ContainsKey("ContentEndpoint"))) {
  Set-Message 'Azure Front Door is not configured on this deployment ...'
  Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
  Throw 'Exception! Azure Front Door is not configured on this deployment.'
}

$rulesEngine = Get-AzFrontDoorRulesEngine -ResourceGroupName $ResourceGroupName -FrontDoorName $webSiteName -Name "$webSiteName-rulesEngine"
if (!($rulesEngine.RulesEngineRules | Where-Object Name -eq 'DisableApiCacheRedirect')) {
  # Get HTTPS and storage redirect rules
  $httpsRedirectRule = $rulesEngine.RulesEngineRules | Where-Object Name -eq 'HttpsRedirect'
  $storageRedirectRule = $rulesEngine.RulesEngineRules | Where-Object Name -eq 'StorageRedirect'
  $storageRedirectRule.Priority = 2

  # Add rule for disabling cache in API calls
  Set-Message 'Adding rule for disabling caching in API calls ...'
  $matchConditionObject = New-AzFrontDoorRulesEngineMatchConditionObject -MatchVariable RequestPath -Operator BeginsWith -MatchValue "api/" -Transform Lowercase
  $actionObject = New-AzFrontDoorRulesEngineActionObject -ForwardingProtocol HttpsOnly -ResourceGroupName $ResourceGroupName -FrontDoorName $webSiteName -BackendPoolName "WebAppPool"
  $rulesObject = New-AzFrontDoorRulesEngineRuleObject -Name "DisableApiCacheRedirect" -Priority 1 -Action $actionObject -MatchCondition $matchConditionObject -MatchProcessingBehavior Stop
  Set-AzFrontDoorRulesEngine -ResourceGroupName $ResourceGroupName -FrontDoorName $webSiteName -Name "$webSiteName-rulesEngine" -Rule $httpsRedirectRule, $rulesObject, $storageRedirectRule

  # Purge AFD cache and reset deployment automation function
  Set-Message 'Purging Front Door cache and resetting deployment automation function ...'
  Remove-AzFrontDoorContent -ResourceGroupName $ResourceGroupName -Name $webSiteName -ContentPath "/*"
}
else {
  # Azure Front Door already has latest configuration on this deployment
  Set-Message 'Azure Front Door already has latest configuration on this deployment ...'
}

Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl