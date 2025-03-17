Param(
    [Parameter(Mandatory = $true)][string]$PackageVersion,
    [Parameter(Mandatory = $true)][string[]]$AMAResourceIds
)

foreach($AMAResourceId in $AMAResourceIds)
{
    $RefreshPermissionsAPI = "https://management.azure.com/$($AMAResourceId.Trim('/'))/refreshPermissions?targetVersion=$($PackageVersion.Trim())&api-version=2021-07-01"
    Write-Host "Calling API: $RefreshPermissionsAPI"
    az rest --method post --url $RefreshPermissionsAPI
}