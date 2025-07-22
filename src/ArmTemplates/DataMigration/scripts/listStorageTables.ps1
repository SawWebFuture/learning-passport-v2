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

Write-Host "Setting storage tables in environment variable."
$tableList = Get-AzStorageTable -Context $context | Where-Object { $_.Name.StartsWith('Forum') } | ForEach-Object { $_.Name }

Write-Host "Number of storage tables to copy: $($tableList.Count)"

$env:TABLE_LIST = $tableList -join ";"

