param(
   [Parameter(Mandatory = $true)]
   [string]$containerRegistryName,
   
   [Parameter(Mandatory = $true)]
   [string]$resourceGroupName,
   
   [Parameter(Mandatory = $true)]
   [string]$parentContainerRegistryResourceId,
   
   [Parameter(Mandatory = $false)]
   [string]$imageTag = 'latest'
)

$ErrorActionPreference = "Stop"

Write-Host "Creating Azure Container Registry $containerRegistryName in resource group $resourceGroupName"
az acr create --name $containerRegistryName --resource-group $resourceGroupName --sku Basic
if (-not $?) {
   throw "There was an error while trying to create the ACR $containerRegistryName."
}

Write-Host "Azure Container Registry $containerRegistryName created successfully in resource group $resourceGroupName"

# Build and push images steps (we assume the use has docker engine installed)
# Define the variables in the shell
$env:CONTAINER_REGISTRY = $containerRegistryName
$env:IMAGE_TAG = $imageTag

$migrationToolImageName = "ams-migration-asset:$imageTag"
$migrationCronJobImageName = "ams-migration-scheduled:$imageTag"
$migrationApiImageName = "ams-migration-api:$imageTag"

# Importing required images from parent ACR
Write-Host "Importing migration tool image from parent ACR"
az acr import `
   --name $containerRegistryName `
   --source $migrationToolImageName `
   --image $migrationToolImageName `
   --registry $parentContainerRegistryResourceId

Write-Host "Importing migration cron job image from parent ACR"
az acr import `
   --name $containerRegistryName `
   --source $migrationCronJobImageName `
   --image $migrationCronJobImageName `
   --registry $parentContainerRegistryResourceId

Write-Host "Importing migration api image from parent ACR"
az acr import `
   --name $containerRegistryName `
   --source $migrationApiImageName `
   --image $migrationApiImageName `
   --registry $parentContainerRegistryResourceId

Write-Host "Azure Container Registry $containerRegistryName images pushed successfully"


