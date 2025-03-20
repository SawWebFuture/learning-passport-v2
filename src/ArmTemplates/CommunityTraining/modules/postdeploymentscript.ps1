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
$functionappBaseUrl = "https://$functionAppName.azurewebsites.net/"
$startupEndpoint = "${functionappBaseUrl}admin/functions/CTAsyncInitialization"
$maxRetries = 3
$retryDelay = 15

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
    
    Write-Host "Function App url: $($startupEndpoint)" -ForegroundColor Yellow
    Invoke-WebRequest -Uri $startupEndpoint -Method POST -Headers @{"x-functions-key" = "$($keys.masterKey)" } -ContentType "application/json" -Body '{ "input": "MCTStartup" }'
}

Get-FunctionAppZipPackage
Publish-FunctionAppPackage

## Sometimes, Azure Functions locks files when updating, causing issues like "The file 'C:\home\site\wwwroot\worker.config.json' was not found."
## Restart the function app to ensure all files are unlocked and ready for use.
Restart-AzFunctionApp -ResourceGroupName $resourceGroupName -Name $functionAppName -Force -Verbose

## wait for 30s until the function app starts up
Start-Sleep -Seconds 30

## check if the function app is up and running
## if not, retry 3 times with a 15s delay between retries
for ($i = 1; $i -le $maxRetries; $i++) {
    try {
        $response = Invoke-WebRequest -Uri $functionappBaseUrl -Method GET
        
        if ($response.StatusCode -ne 200) {
            Write-Host "Function App is still not up - Response: $response" -ForegroundColor Yellow
        } else {
            Write-Host "Function App is up and running" -ForegroundColor Green
            break
        }
    } catch {
        Write-Host "Function App status check failed. Retrying in $retryDelay seconds..." -ForegroundColor Yellow
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Yellow
    }

    Start-Sleep -Seconds $retryDelay
}

Start-MCTStartup
## dev note - when the corresponding bicep gets compiled to JSON,
## the powershell content is copied as a string into a template variable
