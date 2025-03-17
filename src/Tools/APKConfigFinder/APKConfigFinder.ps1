Param(
    [Parameter(Mandatory = $true)][string[]]$WebsiteNames
  )
  
  # Constants
  $ResourceGroupName = "SangamProductionResources"
  $StorageAccountName = "sangamapps2"
  $ContainerName = "mobileapkautomation"
  $AppConfigsPath = "$env:TEMP\MCTAppConfigs"

  # User Authentication
  Connect-AzAccount | Out-Null

  # Retrieve Storage context
  $storageContext = (Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $StorageAccountName).Context

  # Create temporary directory
  New-Item -Path $AppConfigsPath -ItemType "Directory" -Force | Out-Null

  # Download all mobile app config files
  Get-AzStorageBlob -Container $ContainerName -Blob *.ps1 -Context $storageContext `
  | Get-AzStorageBlobContent -Path $AppConfigsPath -Force | Out-Null

  # Output all config filenames containing a website from the provided list
  foreach ($websiteName in $WebsiteNames) {
    $website = "https://$websiteName.azurewebsites.net"
    $matchingConfigs = Get-ChildItem -Recurse -Path $AppConfigsPath | Select-String $website -List 
    $paths = $matchingConfigs | Select Path
    $fileNames = $matchingConfigs | Select Filename
  
    if ($matchingConfigs) {
      Write-Host "`nWebsite: $website`nAPK Configs: $($fileNames.Filename)"
      foreach ($path in $($paths.Path)) {
        $packageName = $( Select-String -Path $path "PackageName" -List | Select Line).Line -replace '[" ]', ''
        $playStoreURL = $packageName -replace '\$Global:PackageName=', 'https://play.google.com/store/apps/details?id='
  
        Write-Host "$playStoreURL"
      }
    }
  }

  # Remove temporary directory
  Remove-Item -Path $AppConfigsPath -Recurse