# 0. Define parameters
param(
    [Parameter(Mandatory = $true)] [string]$subscriptionId,
    [Parameter(Mandatory = $true)] [string]$resourceGroup,
    [Parameter(Mandatory = $true)] [string]$zipDeployPackageUrl,
    [Parameter(Mandatory = $true)] [string]$functionAppPackageUrl,
    [Parameter(Mandatory = $true)] [string]$dacpacUrl,
    [Parameter(Mandatory = $true)] [string]$sqlPackageUrl,
    [Parameter(Mandatory = $true)] [string]$portalName,
    [Parameter(Mandatory = $true)] [string]$portalAdminEmailAddress
)

$env:RESOURCE_GROUP_NAME = $resourceGroup
$env:PORTAL_NAME = $portalName
$env:PORTAL_ADMIN_EMAIL_ADDRESS = $portalAdminEmailAddress

$env:ZIP_DEPLOY_PACKAGE_URL = $zipDeployPackageUrl
$env:FUNCTION_APP_PACKAGE_URL = $functionAppPackageUrl
$env:DACPAC_URL = $dacpacUrl
$env:SQL_PACKAGE_URL = $sqlPackageUrl

# 1. Set Azure subscription context
Write-Host "Setting Azure subscription context..."
az account set --subscription $subscriptionId

# 2. Clear residual files before deployment
Write-Host "Clearing residual files from app service staging slot..."
$kuduCommandApi = "https://${portalName}-staging.scm.azurewebsites.net/api/command"
$accessToken = az account get-access-token --query accessToken --output tsv

$headers = @{ 
    Authorization = "Bearer $accessToken" 
    "Content-Type" = "application/json"
}

$body = @{
    command = "find . ! -name 'assetlinks.json' -delete"
    dir = "/home/site/wwwroot"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri $kuduCommandApi -Method Post -Headers $headers -Body $body
if ($response -ne $null) {
    Write-Host "Files cleared successfully!" -ForegroundColor Green
} else {
    Write-Host "Failed to clear files." -ForegroundColor Red
    exit 1
}

# 3. Deploy the Bicep template
Write-Host "Starting deployment..."
$deploymentName = "Deployment-" + (Get-Date -Format "yyyyMMdd-HHmmss")

az deployment group create `
  --name $deploymentName `
  --resource-group $resourceGroup `
  --template-file ..\azuredeployupdate.bicep `
  --parameters ..\azuredeployupdate.bicepparam `

# 4. Check final deployment status
$deploymentStatus = az deployment group show --resource-group $resourceGroup --name $deploymentName --query "properties.provisioningState" --output tsv
if ($deploymentStatus -ne "Succeeded") {
    Write-Host "Deployment failed!" -ForegroundColor Red
    exit 1
}
Write-Host "Deployment completed successfully!" -ForegroundColor Green

# 5. Update staging slot with production slot application settings
Write-Host "Updating staging slot with production slot application settings..."
try {
    $appSettings = (Get-AzWebApp -ResourceGroupName $resourceGroup -Name $portalName).SiteConfig.AppSettings

    $appSettingsHashTable = @{}
    $appSettings | ForEach-Object { $appSettingsHashTable[$_.Name] = $_.Value }

    Set-AzWebAppSlot -ResourceGroupName $resourceGroup -Name $portalName -Slot "staging" -AppSettings $appSettingsHashTable
    Write-Host "Staging slot application settings updated successfully!" -ForegroundColor Green
} catch {
    Write-Host "Staging slot application settings update failed." -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# 6. Start the staging slot and ensure it is running
Write-Host "Checking if the staging slot is running..."
$stagingSlotState = az webapp show --resource-group $resourceGroup --name $portalName --slot staging --query "state" --output tsv

if ($stagingSlotState -ne "Running") {
    Write-Host "Staging slot is not running. Aborting health check!" -ForegroundColor Red
    exit 1
}
Write-Host "Staging slot is in running state." -ForegroundColor Green

# 7. Perform health check on staging slot
$stagingSlotHealthCheckUrl = "https://$portalName-staging.azurewebsites.net/api/v1/health"
Write-Host "Performing health check on: $stagingSlotHealthCheckUrl"

$stagingSlotHealthy = $false
$maxRetries = 3
$retryDelay = 15

for ($i = 1; $i -le $maxRetries; $i++) {
    try {
        $response = az rest --method get --uri $stagingSlotHealthCheckUrl --output json | ConvertFrom-Json

        if ($response.OverAllStatus -eq 0) {
            Write-Host "Staging slot is healthy!" -ForegroundColor Green
            $stagingSlotHealthy = $true
            break
        } else {
            Write-Host "Health check failed (Attempt $i/$maxRetries) - Response: $response" -ForegroundColor Yellow
        }
    } catch {
        Write-Host "Health check request failed (Attempt $i/$maxRetries). Retrying in $retryDelay seconds..." -ForegroundColor Yellow
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Yellow
    }

    Start-Sleep -Seconds $retryDelay
}

# 8. Proceed with slot swap if staging slot is healthy
if ($stagingSlotHealthy)  {
    Write-Host "Staging slot is healthy. Proceeding with swap..." -ForegroundColor Green

    az webapp deployment slot swap `
        --resource-group $resourceGroup `
        --name $portalName `
        --slot staging `
        --target-slot production

    Write-Host "Slot swap completed successfully!" -ForegroundColor Green
} else {
    Write-Host "Staging slot is NOT healthy. Skipping swap." -ForegroundColor Red
}

Write-Host "Exiting UpdateDeployment script."