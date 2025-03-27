# publish-artifact.ps1

# Step 1: Install 7zip for compression
Write-Host "Installing 7zip for compression..."
choco install 7zip

# Step 2: Prepare & Publish MlxDatabase.dacpac
Write-Host "Preparing & Publishing MlxDatabase.dacpac..."
$sourceDir = "${env:GITHUB_WORKSPACE}"
$destinationDir = "${env:GITHUB_WORKSPACE}\Deployment"
New-Item -Name "Deployment" -ItemType Directory -Path $destinationDir -Force
Copy-Item "$sourceDir\src\Databases\FullTextEnabled\MlxDatabase.dacpac" -Destination "$destinationDir" -Force
Write-Host "FullTextEnabled MlxDatabase.dacpac published successfully."

# Step 3: Prepare & Publish ZipDeployPackage.zip
Write-Host "Preparing & Publishing ZipDeployPackage.zip..."
$packageDate = Get-Date -Format u
Set-Location -Path "$sourceDir\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\bin\Release\net8.0\win-x64\publish"
(Get-Content ".\appsettings.json").Replace("_PACKAGE_BUILD_DATE_", $packageDate).Replace("_IRONPDF_LICENSE_KEY_", $env:IronPdfLicenseKey) | Set-Content ".\appsettings.json"
(Get-Content ".\App_Data\Jobs\continuous\CertificateGeneratorJob\appsettings.json").Replace("_IRONPDF_LICENSE_KEY_", $IronPdfLicenseKey) | Set-Content ".\App_Data\Jobs\continuous\CertificateGeneratorJob\appsettings.json"
Compress-Archive -Path ".\*" -DestinationPath "$destinationDir\ZipDeployPackage.zip"
Write-Host "ZipDeployPackage.zip published successfully."

# Step 4: Prepare & Publish ZipDeployPackageOffline.zip
Write-Host "Preparing & Publishing ZipDeployPackageOffline.zip..."
$packageDate = Get-Date -Format u
Set-Location -Path "$sourceDir\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\bin\Release\net8.0\linux-x64\publish"
(Get-Content ".\appsettings.json").Replace("_PACKAGE_BUILD_DATE_", $packageDate).Replace("_IRONPDF_LICENSE_KEY_", $env:IronPdfLicenseKey) | Set-Content ".\appsettings.json"
Compress-Archive -Path ".\*" -DestinationPath "$destinationDir\ZipDeployPackageOffline.zip"
Write-Host "ZipDeployPackageOffline.zip published successfully."

# Step 5: Publish IoT dependencies
Write-Host "Publishing IoT dependencies..."
$destinationDirIoT = "${env:GITHUB_WORKSPACE}\IoT"
New-Item -Name "IoT" -ItemType Directory -Path $destinationDirIoT -Force
Copy-Item "$sourceDir\src\Offline\nginx" -Destination "$destinationDirIoT\nginx" -Recurse -Force
Copy-Item "$sourceDir\src\Databases\FullTextDisabled\MlxDatabase.dacpac" -Destination "$destinationDirIoT" -Force
Copy-Item "$sourceDir\src\Offline\MCTIoT\config\deployment.amd64.json" -Destination "$destinationDirIoT" -Force
Copy-Item "$sourceDir\src\Offline\MCTIoT\config\EdgeDeploymentJsonFile.json" -Destination "$destinationDirIoT" -Force
Copy-Item "$sourceDir\src\FrontEnd\WebSites\LearnerWebSite\MlxLearningWebSite\Dockerfile" -Destination "$destinationDirIoT" -Force
Write-Host "IoT artifacts published successfully."

# Step 6: Prepare & Publish TaskAutomationFunction.zip
Write-Host "Preparing & Publishing TaskAutomationFunction.zip..."
Compress-Archive -Path "$sourceDir\src\Functions\.NET\TaskAutomationFunction\bin\Release\net8.0\win-x64\publish\*" -DestinationPath "$destinationDir\TaskAutomationFunction.zip"
Write-Host "TaskAutomationFunction.zip published successfully."

# Step 7: Prepare & Publish EncoderJob.zip
Write-Host "Preparing & Publishing EncoderJob.zip..."
Compress-Archive -Path "$sourceDir\src\FrontEnd\WebSites\LearnerWebSite\FFMpegEncoder.Job\bin\Release\net8.0\publish\*" -DestinationPath "$destinationDir\EncoderJob.zip"
Write-Host "EncoderJob.zip published successfully."

# Step 8: Publish ARM Templates & parameter files
Write-Host "Publishing ARM Templates & parameter files..."
$destinationDirARM = "${env:GITHUB_WORKSPACE}\ARMTemplates"
Copy-Item -Path "$sourceDir\src\FrontEnd\WebSites\LearnerWebSite\MlxAzureResourceGroup\Automation" -Destination "$destinationDirARM" -Recurse -Force
Write-Host "ARMTemplates published successfully."

# Step 9: Publish API Automation tests
Write-Host "Publishing API Automation tests..."
$destinationDirAPITests = "${env:GITHUB_WORKSPACE}\APITests"
Copy-Item -Path "$sourceDir\src\Tools\ApiAutomation" -Destination "$destinationDirAPITests" -Recurse -Force
Write-Host "APITests published successfully."

# Step 10: Publish UI Automation tests
Write-Host "Publishing UI Automation tests..."
$destinationDirUITests = "${env:GITHUB_WORKSPACE}\UITests"
Copy-Item -Path "$sourceDir\src\FrontEnd\WebSites\LearnerWebSite\PlaywrightE2ETests" -Destination "$destinationDirUITests" -Recurse -Force
Write-Host "UITests published successfully."

# Step 11: Publish Load tests
Write-Host "Publishing Load tests..."
$destinationDirLoadTests = "${env:GITHUB_WORKSPACE}\LoadTests"
Copy-Item -Path "$sourceDir\src\LoadTests" -Destination "$destinationDirLoadTests" -Recurse -Force
Write-Host "LoadTests published successfully."

# Step 12: Upload deployment artifacts
#Write-Host "Uploading Deployment Artifacts..."
#$destinationPath = "$destinationDir\*"
#Write-Host "Uploading from: $destinationPath"
#Upload-Artifact -Path $destinationPath -Name "deployment-artifacts"

#Write-Host "All deployment artifacts have been successfully published."
