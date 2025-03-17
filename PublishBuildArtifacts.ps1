Param(
    [Parameter(Mandatory = $true)][string]$SourceDirectory,
    [Parameter(Mandatory = $true)][string]$DestinationDirectory,
    [Parameter(Mandatory = $true)][string]$IronPdfLicenseKey
)

# Publish FullTextEnabled MlxDatabase.dacpac
New-Item -Name "Deployment" -ItemType Directory -Path "$DestinationDirectory" -Force
Copy-Item "$SourceDirectory\src\Databases\FullTextEnabled\MlxDatabase.dacpac" -Destination "$DestinationDirectory\Deployment" -Force
Write-Host "FullTextEnabled MlxDatabase.dacpac published successfully."

# Prepare & Publish ZipDeployPackage.zip
$packageDate = Get-Date -Format u
Set-Location -Path "$SourceDirectory\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\bin\Release\net8.0\win-x64\publish"
(Get-Content ".\appsettings.json").Replace("_PACKAGE_BUILD_DATE_",$packageDate).Replace("_IRONPDF_LICENSE_KEY_", $IronPdfLicenseKey) | Set-Content ".\appsettings.json"
(Get-Content ".\App_Data\Jobs\continuous\CertificateGeneratorJob\appsettings.json").Replace("_IRONPDF_LICENSE_KEY_", $IronPdfLicenseKey) | Set-Content ".\App_Data\Jobs\continuous\CertificateGeneratorJob\appsettings.json"
Compress-Archive -Path ".\*" -DestinationPath "$DestinationDirectory\Deployment\ZipDeployPackage.zip"
Write-Host "ZipDeployPackage.zip published successfully."

# Prepare & Publish ZipDeployPackageOffline.zip
$packageDate = Get-Date -Format u
Set-Location -Path "$SourceDirectory\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\bin\Release\net8.0\linux-x64\publish"
(Get-Content ".\appsettings.json").Replace("_PACKAGE_BUILD_DATE_", $packageDate).Replace("_IRONPDF_LICENSE_KEY_", $IronPdfLicenseKey) | Set-Content ".\appsettings.json"
Compress-Archive -Path ".\*" -DestinationPath "$DestinationDirectory\Deployment\ZipDeployPackageOffline.zip"
Write-Host "ZipDeployPackageOffline.zip published successfully."

# Publish IoT dependencies
New-Item -Name "IoT" -ItemType Directory -Path "$DestinationDirectory" -Force
Copy-Item "$SourceDirectory\src\Offline\nginx" -Destination "$DestinationDirectory\IoT\nginx" -Recurse -Force
Copy-Item "$SourceDirectory\src\Databases\FullTextDisabled\MlxDatabase.dacpac" -Destination "$DestinationDirectory\IoT" -Force
Copy-Item "$SourceDirectory\src\Offline\MCTIoT\config\deployment.amd64.json" -Destination "$DestinationDirectory\IoT" -Force
Copy-Item "$SourceDirectory\src\Offline\MCTIoT\config\EdgeDeploymentJsonFile.json" -Destination "$DestinationDirectory\IoT" -Force
Copy-Item "$SourceDirectory\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\Dockerfile" -Destination "$DestinationDirectory\IoT" -Force
Write-Host "IoT artifacts published successfully."

# Prepare & Publish TaskAutomationFunction.zip
Compress-Archive -Path "$SourceDirectory\src\Functions\.NET\TaskAutomationFunction\bin\Release\net8.0\win-x64\publish\*" -DestinationPath "$DestinationDirectory\Deployment\TaskAutomationFunction.zip"
Write-Host "TaskAutomationFunction.zip published successfully."

# Prepare & Publish DeploymentAutomationFunction.zip
Compress-Archive -Path "$SourceDirectory\src\Functions\Powershell\DeploymentAutomationFunctions\*" -DestinationPath "$DestinationDirectory\Deployment\DeploymentAutomationFunction.zip"
Write-Host "DeploymentAutomationFunction.zip published successfully."

# Publish ARM Templates & parameter files
Copy-Item -Path "$SourceDirectory\src\FrontEnd\WebSites\LearnerWebSite\MlxAzureResourceGroup\Automation" -Destination "$DestinationDirectory\ARMTemplates" -Recurse -Force
Write-Host "ARMTemplates published successfully."

# Publish API Automation tests
Copy-Item -Path "$SourceDirectory\src\Tools\ApiAutomation" -Destination "$DestinationDirectory\APITests" -Recurse -Force
Write-Host "APITests published successfully."

# Publish UI Automation tests
Copy-Item -Path "$SourceDirectory\src\FrontEnd\WebSites\LearnerWebSite\PlaywrightE2ETests" -Destination "$DestinationDirectory\UITests" -Recurse -Force
Write-Host "UITests published successfully."

# Publish Load tests
Copy-Item -Path "$SourceDirectory\src\LoadTests" -Destination "$DestinationDirectory\LoadTests" -Recurse -Force
Write-Host "LoadTests published successfully."

# Cleaning up (SDL false-positives etc.)
Set-Location -Path $SourceDirectory
Get-ChildItem -Recurse -Filter "Microsoft.Data.SqlClient.SNI.pdb" | Remove-Item