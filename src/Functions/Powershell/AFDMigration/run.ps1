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

Set-Message -Message 'Integrating Azure Front Door with existing Microsoft Community Training portal ...'

$MaxRunsForAFDMigrationScript = 3
$AFDTemplateUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/frontDoorTemplate.json"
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

$statsPartitionKey = "AFDMigration"
$statsRowKey = $deploymentId.ToString()

# Validate number of retries
$statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
if (!$statsRow) {
  Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1}
  Write-Output "Number of runs : 1"
}
else {
	Write-Output "Number of runs completed : $($statsRow.Runs)"
  if ($statsRow.Runs -ge $MaxRunsForAFDMigrationScript) {
    Set-Message 'Already done with maximum allowed script runs ...'
    Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
    Throw 'Exception! Already done with maximum allowed script runs.'
  }
  else {
    $statsRow.Runs = $statsRow.Runs + 1
    $statsRow | Update-AzTableRow -Table $scriptStatsTable
  }
}

# Getting blob storage domain name
Set-Message -Message 'Getting blob storage domain name ...'
$storageDomainName = $storageAccount.PrimaryEndpoints.Blob.Split('/')[2]

# Getting app service domain name
Set-Message -Message 'Getting app service domain name ...'
$ProductionApp = (Get-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName)
$webAppDomainName = $ProductionApp.DefaultHostName

# Getting app service configuration settings
Set-Message 'Getting app service configuration settings ...'
$appSettingsList = $ProductionApp.SiteConfig.AppSettings
$appSettingsHashTable = @{}
$appSettingsList | ForEach-Object { $appSettingsHashTable.Add($_.Name, $_.Value) }

If ($appSettingsHashTable.ContainsKey("ContentEndpoint")) {
  Set-Message 'Azure Front Door is already configured on this deployment ...'
  Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
  Throw 'Exception! Azure Front Door is already configured on this deployment.'
}

Set-Message -Message 'Deploying Azure Front Door resources ...'
New-AzResourceGroupDeployment -Name 'frontDoorDeployment' `
                              -ResourceGroupName $ResourceGroupName `
                              -TemplateUri $AFDTemplateUrl `
                              -location	'global' `
                              -webSiteName $webSiteName `
                              -webAppDomainName $webAppDomainName `
                              -storageDomainName $storageDomainName `
                              -Verbose

# Getting front door rules engine configuration
Set-Message 'Getting front door rules engine configuration ...'
$frontDoor = Get-AzFrontDoor -ResourceGroupName $ResourceGroupName -Name $webSiteName
$rulesEngines = Get-AzFrontDoorRulesEngine -ResourceGroupName $ResourceGroupName -FrontDoorName $webSiteName

# Adding rules engine to front door routing rule
Set-Message 'Adding rules engine to front door routing rule ...'
$frontDoor.RoutingRules[0].RulesEngineId = $rulesEngines[0].Id
Set-AzFrontDoor -InputObject $frontDoor

# Updating app service configuration to use Azure Front Door
Set-Message 'Updating app service configuration to use Azure Front Door ...'
$appSettingsHashTable['ContentEndpoint'] = "https://$webSiteName.azurefd.net/storage"
Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName -AppSettings $appSettingsHashTable

Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl