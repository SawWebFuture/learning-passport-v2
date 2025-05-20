param(
    [Parameter(Mandatory = $true)]
    [string]$subscriptionId,

    [Parameter(Mandatory = $true)]
    [string] $resourceGroupName,

    [Parameter(Mandatory = $false)]
    [string] $location,

    [Parameter(Mandatory = $true)]
    [string] $portalName,

    [Parameter(Mandatory = $true)]
    [string] $portalAdminEmailAddress,

    [Parameter(Mandatory = $true)]
    [string] $identityType,

    [Parameter(Mandatory = $true)]
    [string] $tenantId,

    [Parameter(Mandatory = $true)]
    [string] $domainName,

    [Parameter(Mandatory = $true)]
    [string] $clientId,

    [Parameter(Mandatory = $true)]
    [string] $clientSecret,

    [Parameter(Mandatory = $false)]
    [string] $b2cAuthenticationPolicy,

    [Parameter(Mandatory = $true)]
    [string] $appServicePlanSku,
    
    [Parameter(Mandatory = $true)]
    [string] $sqlDatabaseSku,
    
    [Parameter(Mandatory = $true)]
    [string] $ffmpegBinaryUrl,
    
    [Parameter(Mandatory = $true)]
    [string] $zipDeployPackageUrl,
    
    [Parameter(Mandatory = $true)]
    [string] $sqlPackageUrl,
    
    [Parameter(Mandatory = $true)]
    [string] $functionAppPackageUrl,
    
    [Parameter(Mandatory = $true)]
    [string] $dacpacUrl,

    [Parameter(Mandatory = $true)]
    [string] $encodingJobPackageUrl,

    [Parameter(Mandatory = $true)]
    [string] $networkSecurityPerimeterName
)

function Get-ValidateParameter {
    Param(
        [Parameter(Mandatory = $true)]
        [ValidateNotNullorEmpty()]
        [string] $variable
    )

    Process { $variable }
}

$ErrorActionPreference = "Stop"

$encodingJobImageName = 'ffmpeg-encoder-job'
$encodingJobImageTag = 'latest'

Write-Host 'Validating authentication parameters'

Get-ValidateParameter -variable $tenantId
Get-ValidateParameter -variable $domainName
Get-ValidateParameter -variable $clientId
Get-ValidateParameter -variable $clientSecret

switch ($identityType) {
    AzureADB2C {
        Get-ValidateParameter -variable $b2cAuthenticationPolicy
    }
}

$env:RESOURCE_GROUP_NAME = $resourceGroupName
$env:PORTAL_NAME = $portalName
$env:PORTAL_ADMIN_EMAIL_ADDRESS = $portalAdminEmailAddress

$env:IDENTITY_TYPE = $identityType
$env:TENANT_ID = $tenantId
$env:DOMAIN_NAME = $domainName
$env:CLIENT_ID = $clientId
$env:CLIENT_SECRET = $clientSecret

$env:APP_SERVICE_PLAN_SKU = $appServicePlanSku
$env:SQL_DATABASE_SKU = $sqlDatabaseSku
$env:NSP_NAME = $networkSecurityPerimeterName

$env:ZIP_DEPLOY_PACKAGE_URL = $zipDeployPackageUrl
$env:SQL_PACKAGE_URL = $sqlPackageUrl
$env:FUNCTION_APP_PACKAGE_URL = $functionAppPackageUrl
$env:DACPAC_URL = $dacpacUrl
$env:ENCODER_JOB_PACKAGE_URL = $encodingJobPackageUrl
$env:FFMPEG_BINARY_URL = $ffmpegBinaryUrl

Write-Host "Setting Azure subscription context..."
az account set --subscription $subscriptionId

$resourceGroup = az group show --name $resourceGroupName

if (-not $resourceGroup) {
    Write-Host "Resource group $resourceGroupName does not exist."
    Get-ValidateParameter -variable $location
    Write-Host "Creating resource group $resourceGroupName in $location"
    az group create --name $resourceGroupName --location $location
    if (-not $?) {
        throw "There was an error while creating the resource group $resourceGroupName in $location"
    }
}

# identity params
Switch ($identityType) {
    AzureADB2C {
        $env:AUTHENTICATION_POLICY = $b2cAuthenticationPolicy
    }
}

$env:IMAGE_NAME = $encodingJobImageName
$env:IMAGE_TAG = $encodingJobImageTag

$mainDeploymentStackName = "$($portalName)-main-infra"

Write-Host "Deploying resources for Community Training"
az stack group create `
    --name $mainDeploymentStackName `
    --resource-group $env:RESOURCE_GROUP_NAME `
    --template-file ..\azuredeploy.bicep `
    --deny-settings-mode none `
    --parameters ..\azuredeploy.bicepparam `
    --action-on-unmanage deleteResources

if (-not $?) {
    throw "There was an error while trying to deploy resources for Community Training"
}

Write-Host "Successfully deployed resources for Community Training"

