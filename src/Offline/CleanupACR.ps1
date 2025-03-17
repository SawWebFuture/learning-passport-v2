Param(
    # Define ACR Name
    [Parameter (Mandatory=$true)]
    [ValidateNotNullOrEmpty()]
    [String] $AzureRegistryName,

    # Define Azure Subscription Name
    [Parameter (Mandatory=$false)]
    [ValidateNotNullOrEmpty()]
    [String] $SubscriptionName,
  
    # Number of images to retain per respository
    [Parameter (Mandatory=$false)]
    [ValidateNotNullOrEmpty()]
    [Int] $ImagestoKeep = 10,

    # Enable deletion or just run in scan mode
    [Parameter (Mandatory=$false)]
    [ValidateNotNullOrEmpty()]
    [String] $EnableDelete = "no",

    # Specify repository to cleanup (if not specified will default to all repositories within the registry)
    [Parameter (Mandatory=$false)]
    [ValidateNotNullOrEmpty()]
    [String] $Repository
)

$imagesDeleted = 0

if ($SubscriptionName){
    Write-Host "Setting subscription to: $SubscriptionName"
    az account set --subscription $SubscriptionName
}

if ($Repository){
    $RepoList = @("", "", $Repository)
}
else {
    Write-Host "Getting list of all repositories in container registry: $AzureRegistryName"
    $RepoList = az acr repository list --name $AzureRegistryName --output table
}

for($index=2; $index -lt $RepoList.length; $index++){
    $RepositoryName = $RepoList[$index]

    Write-Host ""
    Write-Host "Checking repository: $RepositoryName"
    $RepositoryTags = @(az acr repository show-tags --name $AzureRegistryName --repository $RepositoryName --output tsv --orderby time_desc)
    Write-Host "# Total images:"$RepositoryTags.length" # Images to keep:"$ImagestoKeep

    if ($RepositoryTags.length -gt $ImagestoKeep) {
        Write-Host "Deleting surplus images..."
        for ($item=$ImagestoKeep; $item -lt $RepositoryTags.length; $item++) {
            $ImageName = $RepositoryName + ":" + $RepositoryTags[$item]
            $imagesDeleted++
            if ($EnableDelete -eq "yes") {
                Write-Host "deleting:"$ImageName
                az acr repository delete --name $AzureRegistryName --image $ImageName --yes 
            }
            else {
                Write-Host "dummy delete:"$ImageName
            }
        }
    }
    else {
        Write-Host "No surplus images to delete."
    }
}

Write-Host ""
Write-Host "ACR cleanup completed"
Write-Host "Total images deleted:"$imagesDeleted