param(
    [Parameter(Mandatory = $true)][string]$SubscriptionId,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$StorageAccount
)

$ErrorActionPreference = "Stop"

Write-Host "Setting AzContext to $($SubscriptionId)"
Set-AzContext -Subscription $SubscriptionId

$storagePrimaryKey = (Get-AzStorageAccountKey -ResourceGroupName $ResourceGroupName -Name $StorageAccount)[0].Value
$context = New-AzStorageContext -StorageAccountName $StorageAccount -StorageAccountKey $storagePrimaryKey

Write-Host "Listing storage tables to migrate"
$tableList = Get-AzStorageTable -Context $context | Where-Object { $_.Name.StartsWith('Forum') } | ForEach-Object { $_.Name }

$env:TABLE_LIST = $tableList -join ";"

