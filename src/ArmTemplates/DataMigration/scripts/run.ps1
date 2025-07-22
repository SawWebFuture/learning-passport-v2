[Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSAvoidUsingPlainTextForPassword', 'SourceSqlServerPasswordSecret',
    Justification = 'Azure Key Vault secret name passed in parameters. Secret value resolved by Azure Data Factory runtime')]
[Diagnostics.CodeAnalysis.SuppressMessageAttribute('PSAvoidUsingPlainTextForPassword', 'TargetSqlServerPasswordSecret',
    Justification = 'Azure Key Vault secret name passed in parameters. Secret value resolved by Azure Data Factory runtime')] 
param(
    [Parameter(Mandatory = $true)][string]$SubscriptionId,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$DataFactoryName,
    [Parameter(Mandatory = $true)][string]$SourceSqlServerFQDN,
    [Parameter(Mandatory = $true)][string]$SourceDatabaseName,
    [Parameter(Mandatory = $true)][string]$SourceSqlServerAdmin,    
    [Parameter(Mandatory = $true)][string]$SourceSqlServerPasswordSecret,
    [Parameter(Mandatory = $true)][string]$TargetSqlServerFQDN,
    [Parameter(Mandatory = $true)][string]$TargetDatabaseName,
    [Parameter(Mandatory = $true)][string]$TargetSqlServerAdmin,
    [Parameter(Mandatory = $true)][string]$TargetSqlServerPasswordSecret,
    [Parameter(Mandatory = $true)][string]$SourceStorageAccount,
    [Parameter(Mandatory = $true)][string]$SourceStorageConnectionStringSecret,
    [Parameter(Mandatory = $true)][string]$TargetStorageAccount,
    [Parameter(Mandatory = $true)][string]$TargetStorageConnectionStringSecret,
    [Parameter(Mandatory = $true)][string]$CurrentPortalName,
    [Parameter(Mandatory = $true)][string]$NewPortalName,
    [Parameter(Mandatory = $true)][string]$VaultBaseUrl
)

$ErrorActionPreference = "Stop"

Set-AzContext -Subscription $SubscriptionId

# 3. Invoke Azure Data Factory Pipeline
Write-Host "Triggering Azure Data Factory pipeline..." -ForegroundColor Cyan

$tables = $env:TABLE_LIST.Split([char[]]';' , [System.StringSplitOptions]::RemoveEmptyEntries)

# Start the pipeline run
$pipelineParameters = @{
    sourceServerFQDN                    = $SourceSqlServerFQDN
    sourceDatabaseName                  = $SourceDatabaseName
    sourceServerAdminUsername           = $SourceSqlServerAdmin
    sourceServerAdminPasswordSecretName = $SourceSqlServerPasswordSecret
    targetServerFQDN                    = $TargetSqlServerFQDN
    targetDatabaseName                  = $TargetDatabaseName
    targetServerAdminUsername           = $TargetSqlServerAdmin
    targetServerAdminPasswordSecretName = $TargetSqlServerPasswordSecret
    sourceAccountName                   = $SourceStorageAccount
    sourceAccountKeySecretName          = $SourceStorageConnectionStringSecret
    targetAccountName                   = $TargetStorageAccount
    targetAccountKeySecretName          = $TargetStorageConnectionStringSecret
    currentPortalName                   = $CurrentPortalName
    newPortalName                       = $NewPortalName
    migrateUrls                         = $true
    tables                              = $tables
    vaultBaseUrl                        = $VaultBaseUrl
}

$pipelineRun = Invoke-AzDataFactoryV2Pipeline `
    -ResourceGroupName $ResourceGroupName `
    -DataFactoryName $DataFactoryName `
    -PipelineName "MainPipeline" `
    -Parameter $pipelineParameters

Write-Host "MainPipeline triggered successfully!" -ForegroundColor Green
Write-Host "Pipeline Run ID: $($pipelineRun)" -ForegroundColor Yellow