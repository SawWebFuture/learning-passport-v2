param(
    [Parameter(Mandatory=$true)]
    [string]$resourceGroupName,
    [Parameter(Mandatory=$true)]
    [string]$resourceNamePrefix
)
$ErrorActionPreference = "Stop"
$migrationCronJobName = $resourceNamePrefix + "-amsmigration-job-cron"
az containerapp job start --name $migrationCronJobName --resource-group $resourceGroupName
if (-not $?) {
    throw "There was an error while trying to start the migration cron job $migrationCronJobName."
}