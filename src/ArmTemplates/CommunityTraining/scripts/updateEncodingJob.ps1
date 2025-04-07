param(
    [Parameter(Mandatory = $true)]
    [string]$subscriptionId,

    [Parameter(Mandatory = $true)]
    [string]$resourceGroupName,
    
    [Parameter(Mandatory = $true)]
    [string]$ffmpegBinaryUrl,
    
    [Parameter(Mandatory = $true)]
    [string]$encodingJobPackageUrl,

    [Parameter(Mandatory = $true)]
    [string]$encodingJobName,

    [Parameter(Mandatory = $true)]
    [string]$acrName,

    [Parameter(Mandatory = $false)]
    [string]$encodingJobImageName = 'ffmpeg-encoder-job',

    [Parameter(Mandatory = $false)]
    [string]$encodingJobImageTag = 'latest'
)

$ErrorActionPreference = "Stop"

$currDir = (Get-Location).Path
$dockerContextPath = "$($currDir)\encodingjob"
$dockerFilePath = "$($currDir)\encodingjob\Dockerfile"

<#
.SYNOPSIS
Download and extract a zip file
.DESCRIPTION
Download and extract a zip file
.PARAMETER Url
The URL of the zip file to download
.PARAMETER ExtractPath
The path to extract the zip file to
.EXAMPLE
DownloadAndExtractZip -Url 'https://example.com/file.zip' -ExtractPath 'C:\path\to\extract'
#>
function DownloadAndExtractZip {
    Param(
        [Parameter(Mandatory = $true)]
        [string] $Url,
  
        [Parameter(Mandatory = $true)]
        [string] $ExtractPath
    )
  
    $invalidChars = [System.IO.Path]::GetInvalidFileNameChars() -join ''
    $invalidCharsPattern = "[$invalidChars]"
  
    $absoluteUrlPath = Split-Path -Path (New-Object System.Uri $Url).AbsolutePath -Leaf
    $fileName = $absoluteUrlPath -replace $invalidCharsPattern, '_'
  
    $filePath = Join-Path -Path $env:TEMP -ChildPath $fileName
  
    Invoke-WebRequest -Uri $Url -OutFile $filePath
  
    if (-not $?) {
        throw "There was an error while downloading the zip file from $Url"
    }
  
    Expand-Archive -Path $filePath -DestinationPath $ExtractPath -Force
  
    if (-not $?) {
        throw "There was an error while extracting the zip file to $ExtractPath"
    }
  
    Remove-Item -Path $filePath
}

Write-Host "Setting Azure subscription context..."
az account set --subscription $subscriptionId

Write-Host "Downloading and extracting ffmpeg encoder job package"
DownloadAndExtractZip -Url $encodingJobPackageUrl -ExtractPath $dockerContextPath

# Encode the URL for the ffmpeg binary to be used as a build argument in the Dockerfile
# This is necessary because the & in the URL is interpreted as a command separator in PowerShell
$ffmpegBinaryUrl = $ffmpegBinaryUrl -replace '&', '%26'

Write-Host "Building container image for ffmpeg encoder job"
az acr build `
    --registry $acrName `
    --image "$($acrName).azurecr.io/$($encodingJobImageName):$($encodingJobImageTag)" `
    --file $dockerFilePath $dockerContextPath `
    --secret-build-arg ffmpegBinaryUrl=$ffmpegBinaryUrl

if (-not $?) {
    throw "There was an error while building the ffmpeg encoder job container image."
}

Write-Host "New image built successfully." -ForegroundColor Green

Write-Host "Updating Azure Container App job with new image..."
az containerapp job update `
    --name $encodingJobName `
    --resource-group $resourceGroupName `
    --image "$($acrName).azurecr.io/$($encodingJobImageName):$($encodingJobImageTag)"

if (-not $?) {
    throw "There was an error while updating the Azure Container App job with the new image."
}

Write-Host "Container App job updated successfully." -ForegroundColor Green