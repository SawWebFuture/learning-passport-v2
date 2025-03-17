param(
    [Parameter(Mandatory=$true)]
    [string]$resourceGroupName,
    [Parameter(Mandatory=$true)]
    [string]$location
)
$ErrorActionPreference = "Stop"
az group create --name $resourceGroupName --location $location
if (-not $?) {
    throw "There was an error while trying to create the resource group $resourceGroupName."
}