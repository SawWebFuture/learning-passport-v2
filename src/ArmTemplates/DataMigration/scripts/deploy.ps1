param(
    [Parameter(Mandatory = $true)][string]$SubscriptionId,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$DataFactoryName
)

$ErrorActionPreference = "Stop"

Write-Host "Setting AzContext to $($SubscriptionId)"
Set-AzContext -Subscription $SubscriptionId

$env:ADF_NAME = $DataFactoryName

# 1. Deploy the Bicep file using Azure PowerShell
Write-Host "Deploying Azure Data Factory for migration..." -ForegroundColor Cyan

New-AzResourceGroupDeployment `
    -ResourceGroupName $ResourceGroupName `
    -TemplateFile ..\main.bicep `
    -TemplateParameterFile ..\main.bicepparam `
    -Name "MigrationMain-$(New-Guid)"

Write-Host "Resources deployed successfully!" -ForegroundColor Green
