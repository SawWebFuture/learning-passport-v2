# Parameter help description
param(
    [Parameter(Mandatory = $true)][string]$trainingPortalName,
    [Parameter(Mandatory = $true)][string]$resourceGroupName,
    [Parameter(Mandatory = $true)][string]$subscriptionId,
    [Parameter(Mandatory = $true)][string]$functionAppName
)

Write-Host "Starting post resource provisioning script"

$functionAppPackagePath = "./FunctionAppPackagePath.zip"
$functionKeysEndpoint = "https://management.azure.com/subscriptions/$subscriptionId/resourceGroups/$resourceGroupName/providers/Microsoft.Web/sites/$functionAppName/host/default/listKeys?api-version=2022-03-01"
$startupEndpoint = "https://$functionAppName.azurewebsites.net/admin/functions/CTAsyncInitialization"

<#
.SYNOPSIS
Download zip packages

.DESCRIPTION
Download the main application and task function app
zip packages to local directory.
#>
function Get-FunctionAppZipPackage {
    Write-Host "Downloading TaskFunctionApp.zip"
    Invoke-WebRequest -Uri $env:functionAppPackageUrl -OutFile $functionAppPackagePath -Verbose
}

<#
.SYNOPSIS
Publish Function App package

.DESCRIPTION
Zip deploy the function app zip package.
#>
function Publish-FunctionAppPackage {
    Write-Host "Publishing zip package for task function app"
    Publish-AzWebapp -ResourceGroupName $resourceGroupName -Name $functionAppName -ArchivePath $functionAppPackagePath -Verbose -Force
}

<#
.SYNOPSIS
Trigger the MCTStartup function
#>
function Start-MCTStartup {
    $keysEndpointResponse = Invoke-AzRestMethod -Uri $functionKeysEndpoint -Method POST
    $keys = $keysEndpointResponse.Content | ConvertFrom-Json
      
    Invoke-WebRequest -Uri $startupEndpoint -Method POST -Headers @{"x-functions-key" = "$($keys.masterKey)" } -ContentType "application/json" -Body '{ "input": "MCTStartup" }'
}

Get-FunctionAppZipPackage
Publish-FunctionAppPackage

## wait for 30s until the function app starts up
Start-Sleep -Seconds 30

Start-MCTStartup
## dev note - when the corresponding bicep gets compiled to JSON,
## the powershell content is copied as a string into a template variable
