### Script to build and push MCTWebsite & Server images.

# Step 1: **Define Input Parameters**
param (
    [Parameter(Mandatory = $true)] [string]$IoTArtifactsDirectoryPath,  # Path where IoT deployment artifacts are located
    [Parameter(Mandatory = $true)] [string]$ZipDeployPackageOfflinePath,  # Path where ZipDeployPackageOffline is located
    [Parameter(Mandatory = $true)] [string]$BuildNumber,  # Build number for image tagging
    [Parameter(Mandatory = $true)] [string]$AcrLoginServer  # Azure Container Registry login server URL
)

# Step 2: **Define ACR Repository Names**
$MCTWebsiteRepo = "mctwebsite-oss"
$ServerRepo = "server-oss"

# Step 3: **Create Temporary Working Directory ("IoT") for MCTWebsite Build**
$IoTPath = Join-Path -Path $IoTArtifactsDirectoryPath -ChildPath "IoT"
Write-Host "Creating IoT directory at $IoTPath..."
try {
    New-Item -Path $IoTPath -ItemType Directory -Force
} catch {
    Write-Host "Failed to create IoT directory. Exiting..."
    exit 1
}

# Step 4: **Extract MCTWebsite Deployment Package**
Write-Host "Extracting $ZipDeployPackageOfflinePath to $IoTPath..."
try {
    Expand-Archive -Path $ZipDeployPackageOfflinePath -DestinationPath $IoTPath -Force
} catch {
    Write-Host "Failed to extract MCTWebsite package. Exiting..."
    exit 1
}

# Step 5: **Create Database Schema Directory**
$DatabaseSchemaPath = Join-Path -Path $IoTPath -ChildPath "DatabaseSchema"
Write-Host "Creating DatabaseSchema directory at $DatabaseSchemaPath..."
try {
    New-Item -Path $DatabaseSchemaPath -ItemType Directory -Force
} catch {
    Write-Host "Failed to create DatabaseSchema directory. Exiting..."
    exit 1
}

# Step 6: **Copy DACPAC File**
$DacpacFile = Join-Path -Path $IoTArtifactsDirectoryPath -ChildPath "MlxDatabase.dacpac"
Write-Host "Copying $DacpacFile to $DatabaseSchemaPath..."
try {
    Copy-Item -Path $DacpacFile -Destination $DatabaseSchemaPath -Force
} catch {
    Write-Host "Failed to copy DACPAC file. Exiting..."
    exit 1
}

# Step 7: **Set Nginx Path and Convert Nginx Server Shell Scripts to Unix Format**
$NginxPath = Join-Path -Path $IoTArtifactsDirectoryPath -ChildPath "nginx"

try {
    Write-Host "Converting Server Shell Scripts to Unix Format..."

    $CertSetupData = [System.IO.File]::ReadAllText("$NginxPath/CertificateSetup.sh") -replace "`r",""
    [System.IO.File]::WriteAllText("$NginxPath/CertificateSetupUnix.sh", $CertSetupData)
    Remove-Item "$NginxPath/CertificateSetup.sh"
    Rename-Item "$NginxPath/CertificateSetupUnix.sh" "CertificateSetup.sh"

    $EntrypointData = [System.IO.File]::ReadAllText("$NginxPath/Entrypoint.sh") -replace "`r",""
    [System.IO.File]::WriteAllText("$NginxPath/EntrypointUnix.sh", $EntrypointData)
    Remove-Item "$NginxPath/Entrypoint.sh"
    Rename-Item "$NginxPath/EntrypointUnix.sh" "Entrypoint.sh"
} catch {
    Write-Host "Failed to convert Nginx scripts. Exiting..."
    exit 1
}

# Step 8: **Login to Azure Container Registry**
try {
    Write-Host "Logging in to ACR: $AcrLoginServer..."
    az acr login --name $AcrLoginServer
} catch {
    Write-Host "ACR Login Failed. Exiting..."
    exit 1
}

# Step 9: **Build and Push MCTWebsite Docker Image**
$MCTWebsiteDockerfile = Join-Path -Path $IoTArtifactsDirectoryPath -ChildPath "Dockerfile"
$MCTWebsiteImage = "${AcrLoginServer}/${MCTWebsiteRepo}:${BuildNumber}"

try {
    Write-Host "Building Docker image for MCTWebsite..."
    docker build --tag $MCTWebsiteImage --file $MCTWebsiteDockerfile $IoTArtifactsDirectoryPath 
    Write-Host "Pushing MCTWebsite image..."
    docker push $MCTWebsiteImage
} catch {
    Write-Host "MCTWensite Image Build & Push Failed. Exiting..."
    exit 1
}

# Step 10: **Build and Push Nginx Server Docker Image**
$NginxDockerfile = Join-Path -Path $NginxPath -ChildPath "Dockerfile"
$NginxImage = "${AcrLoginServer}/${ServerRepo}:${BuildNumber}"

try {
    Write-Host "Building Docker image for Nginx server..."
    docker build --tag $NginxImage --file $NginxDockerfile $NginxPath 
    Write-Host "Pushing Nginx server image..."
    docker push $NginxImage
} catch {
    Write-Host "Server Image Build & Push Failed. Exiting..."
    exit 1
}

# Step 11: **Cleanup Temporary Directory**
Write-Host "Removing IoT directory at $IoTPath..."
Remove-Item -Path $IoTPath -Recurse -Force

Write-Host "All images have been successfully built and pushed to ACR."