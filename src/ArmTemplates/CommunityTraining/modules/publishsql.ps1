param(
    [Parameter(Mandatory = $true)][string]$SubscriptionId,
    [Parameter(Mandatory = $true)][string]$ResourceGroupName,
    [Parameter(Mandatory = $true)][string]$UAMIAppId,
    [Parameter(Mandatory = $true)][string]$UAMIDisplayName,
    [Parameter(Mandatory = $true)][string]$SqlServerName,
    [Parameter(Mandatory = $true)][string]$SqlDatabaseName
)

$ErrorActionPreference = 'Stop'

## constants
$dacpacPath = "./MlxDatabase.dacpac"
$sqlPackagePath = "./SqlPackage.zip"
$sqlPackageExtractPath = "./SqlPackage"
$sqlPackageExecutablePath = "./SqlPackage/sqlpackage"

function Get-SqlPackage {
    Write-Host "Downloading SqlPackage"
    Invoke-WebRequest -Uri $env:sqlPackageUrl -OutFile $sqlPackagePath -Verbose
    
    Write-Host "Extracting SqlPackage.zip"
    Expand-Archive -Path $sqlPackagePath -DestinationPath $sqlPackageExtractPath -Force    
}

function Start-DacpacPublish {
    Write-Host "Downloading SQL DACPAC"
    Invoke-WebRequest -Uri $env:dacpacUrl -OutFile $dacpacPath -Verbose

    try {
          
        $connectionString = "Server=tcp:$SqlServerName.database.windows.net,1433;Initial Catalog=$SqlDatabaseName;User Id=${env:sqlAdministratorLogin}@${SqlServerName};Password=${env:databasePassword};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

        # Publishing to SQL database by executing sqlpackage
        Write-Host  "Starting DACPAC publish"
        & $sqlPackageExecutablePath `
            /a:Publish `
            /sf:$dacpacPath `
            /tcs:$connectionString `
            /v:AdminEmailAddress=$env:portalAdminEmailAddress `
            /v:MlxSqlServicePassword=$env:databasePassword `
            /p:BlockOnPossibleDataLoss=false
    
        Write-Host  "Successfully published DACPAC to database"
    }
    catch {
        Write-Host "DACPAC publish failed."
        throw
    }
}

Get-SqlPackage
Start-DacpacPublish
