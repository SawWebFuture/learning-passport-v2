param([AllowEmptyString()][string]$env, [AllowEmptyString()][string]$versionName, [AllowEmptyString()][string]$versionCode, [switch]$Release, [switch]$Debug, [switch]$CreateAllAPKs, [switch]$WithAllCPUs, [switch]$WithTestCPU, [String]$SasToken)
#Resetting this variables as we are using these only for few customers. These will be overridden by the values in config file if they are exists.
$Global:CreateAAB = "false"
$Global:IsExitEnable = "false"
$Global:IsCommentDisabled = "false"
$Global:AndroidScheme = "defaultScheme"
$Global:EnvironmentName = $env
$Root = $PSScriptRoot
$Global:StorageAccountName = "sangamapps2"
$Global:ContainerName = "mobileapkautomation"
$Global:SasToken= $SasToken
$Date = (get-date (get-date).addDays(-1) -format yyyyMMdd)
$Global:ConfigPath = "..\..\MEC_Mobile\MEC_Mobile\app.config"
$Global:ConfigBackupPath = "..\..\MEC_Mobile\MEC_Mobile\app.config.backup.txt"
$Global:ImageDestinationPath = "..\..\MEC_Mobile\MEC_Mobile.Droid\Resources"
$Global:StringResourceDestinationPath = "..\..\MEC_Mobile\MEC_Mobile\LocResources"
$Global:StringResourceSourcePath = "\\simpleloc\drops\Drops\ProjectSangam_2199\$date.2\BinDrops\Android"
$Global:StringResourceSourceEndPath = "src\MEC_Mobile\MEC_Mobile\LocResources\AppResource.resx"
$Global:Languages = @("hi", "te", "ar", "vi", "ms-rMY", "es", "fr")
$Global:StringsXMLSourcePath = "..\..\MEC_Mobile\MEC_Mobile.Droid\Resources\values\strings.xml"
$Global:SyncAdapterXMLSourcePath = "MEC_Mobile\MEC_Mobile.Droid\Resources\xml\syncadapter.xml"
$Global:AuthenticatorXMLSourcePath = "MEC_Mobile\MEC_Mobile.Droid\Resources\xml\authenticator.xml"
$msBuildPath = "$Env:SystemDrive\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin\msbuild.exe"
$ndkDirectoryPath = "$Env:ANDROID_HOME\ndk\21.4.7075529"
$BuildPath = "..\..\MEC_Mobile\MEC_Mobile.Droid"
$CurrentDir = "..\..\Deployment\Mobile\"
$AppSourcePath = "..\..\MEC_Mobile\MEC_Mobile.Droid\bin\Release"
$AppDestinationPath = "..\..\BulkCreatedApps"
$keyStoreFolder = "..\SangamStore\$EnvironmentName"
$csProjFile = "..\..\MEC_Mobile\MEC_Mobile.Droid\MEC_Mobile.Droid.csproj"
$Keystoretool = "$Env:ProgramFiles\Android\jdk\microsoft_dist_openjdk_1.8.0.25\bin\keytool.exe"
$AppFormat = "apk"

function Get-BlobConfigFiles
  {
    [CmdletBinding()]
    param
    (
      [Parameter(Mandatory = $true)][string]$ContainerName,
      [Parameter(Mandatory = $true)][string]$SasToken,
      [Parameter(Mandatory = $true)][string]$EnvironmentName,
      [Parameter(Mandatory = $true)][string]$StorageAccountName,
      [Parameter(Mandatory = $true)][string]$ImageDestinationPath,
      [Parameter(Mandatory = $true)][string]$Root
    )

    $ConfigBlobs = @()
    $Ctx = New-AzStorageContext -SasToken $SasToken -StorageAccountName $StorageAccountName	
    #$ConfigBlobs = Get-AzStorageBlob -Container $ContainerName -Context $Ctx | Where-Object {$_.Name -match $("$EnvironmentName/")}
	$ConfigBlobs = Get-AzStorageBlob -Container $ContainerName -Context $Ctx | Where-Object {$_.Name.split("/")[0] -eq $("$EnvironmentName")}
    If($ConfigBlobs)
    {
      $KeystoreFileBlobName = $ConfigBlobs | Where-Object {$_.Name -match $(".keystore")}
      New-Item -Path (Join-Path $Root (Split-Path $keyStoreFolder -Parent)) -ItemType Directory -Name $EnvironmentName -Force
      #If Keystorefile is missing, Generate it
     If(!($KeystoreFileBlobName))
      {
        $KeystoreFilePath = Join-Path (Join-Path -Path $Root  $keyStoreFolder )"\$EnvironmentName.keystore"
        $Params = "-genkeypair -dname `"cn=$EnvironmentName, ou=unknown  , o=unknown, c=unknown`" -alias $EnvironmentName -keypass $EnvironmentName -keystore $KeystoreFilePath -storepass $EnvironmentName -keyalg RSA -keysize 2048 -validity 182500 --sigalg SHA256withRSA -v"

        $KeytoolOutput = Start-Process -FilePath $Keystoretool -ArgumentList $Params -PassThru -NoNewWindow -wait

        Set-AzStorageBlobContent -Container $containerName -Context $Ctx -File $KeystoreFilePath -Blob "$EnvironmentName\$EnvironmentName.keystore" -BlobType Block -Force
      }
      else
      {
        $KeystoreFilePath = Join-path (Join-Path $Root $keyStoreFolder) $KeystoreFileBlobName.Name.split("/")[1]
        Get-AzStorageBlobContent -Container $ContainerName -Blob $KeystoreFileBlobName.Name -Destination $KeystoreFilePath -Context $Ctx -Force
      } 

      #Download and Execute Config values for global variables.
      $ConfigBlob = $ConfigBlobs | Where-Object { $_.Name -eq ("$EnvironmentName/Config$EnvironmentName.ps1" ) }

      If ($ConfigBlob)
      {
        Get-AzStorageBlobContent  -Container $ContainerName -Blob $ConfigBlob.Name -Destination "Config$EnvironmentName.ps1" -Context $Ctx -Force
        &./Config$EnvironmentName.ps1		
      }
      else
      {
        throw "Config file missing"
      }

      $Source = @("$EnvironmentName/drawable/appicon.png", "$EnvironmentName/drawable-hdpi/appicon.png", "$EnvironmentName/drawable-mdpi/appicon.png", "$EnvironmentName/drawable-xhdpi/appicon.png", "$EnvironmentName/drawable-xxhdpi/appicon.png")

      $Destination = @("$ImageDestinationPath\drawable\appicon.png", "$ImageDestinationPath\drawable-hdpi\appicon.png", "$ImageDestinationPath\drawable-mdpi\appicon.png", "$ImageDestinationPath\drawable-xhdpi\appicon.png", "$ImageDestinationPath\drawable-xxhdpi\appicon.png")

      #Copy Image files
      For ($i = 0; $i -lt $Source.Length; $i++)
      {
        $Blob = $ConfigBlobs | Where-Object { $_.Name -eq $Source[$i] }
        If ($Blob)
        {
          Get-AzStorageBlobContent  -Container $ContainerName -Blob $Blob.Name -Destination (Join-Path $Root $Destination[$i]) -Context $Ctx -Force
        }
        else
        {
          Throw "image files not found!"
        }
      }

      #Copy appsplashscreen file
      $appsplashscreenBlob = $ConfigBlobs | Where-Object { $_.Name -match "$EnvironmentName/drawable/appsplashscreen.png" }

      If ($appsplashscreenBlob)
      {
        Get-AzStorageBlobContent  -Container $ContainerName -Blob $appsplashscreenBlob.Name -Destination (Join-Path $Root "$imageDestinationPath/drawable/appsplashscreen.png") -Context $Ctx -Force
      }
      else
      {
        Throw "appsplashscreen image file not found!"
      }
    }
    Else
    {
      Throw " Blobs does not exists"
    }
  }

function Update-AppConfig {
  [CmdletBinding()]
  param
  (
    [Parameter(Mandatory = $true)][Array]$Languages,
    [Parameter(Mandatory = $true)][string]$StringResourceSourcePath,
    [Parameter(Mandatory = $true)][string]$StringResourceSourceEndPath,
    [Parameter(Mandatory = $true)][string]$StringResourceDestinationPath,
    [Parameter(Mandatory = $true)][string]$configPath,
    [Parameter(Mandatory = $true)][string]$configBackupPath,
    [Parameter(Mandatory = $true)][string]$BaseURL,
    [Parameter(Mandatory = $true)][string]$LoginFlow,
    [Parameter(Mandatory = $true)][string]$AppTitle,
    [Parameter(Mandatory = $true)][string]$ViewJobs,
    [Parameter(Mandatory = $true)][string]$IdentityProvider,
    [Parameter(Mandatory = $true)][string]$SplashscreenBGColor,
    [Parameter(Mandatory = $true)][string]$AppPrimaryColor,
    [Parameter(Mandatory = $true)][string]$AppScreenStatusColor,
    [Parameter(Mandatory = $true)][string]$LocalizableLanguages,
    [Parameter(Mandatory = $true)][string]$AppCenterId,
    [Parameter(Mandatory = $true)][string]$EnableExamAudit,
    [Parameter(Mandatory = $true)][string]$IsExitEnable,
    [Parameter(Mandatory = $true)][string]$IsCommentDisabled,
    [Parameter(Mandatory = $true)][string]$AndroidScheme,
    [Parameter(Mandatory = $true)][string]$PackageName,
    [Parameter(Mandatory = $true)][string]$StringsXMLSourcePath,
    [Parameter(Mandatory = $true)][string]$AuthenticatorXMLSourcePath,
    [Parameter(Mandatory = $true)][string]$SyncAdapterXMLSourcePath    
  )
  
  try {
    For ($i = 0; $i -lt $Languages.Length; $i++) {
      $language = $Languages[$i]	
      $LocSource = "$StringResourceSourcePath\$language\$StringResourceSourceEndPath"
      
      #Change destination file name as per the language code
      if ($language -match "-rMY") {
        $language = $language -replace '-rMY', ''
      }
      
      $LocDestination = "$StringResourceDestinationPath\AppResource.$language.resx"
      
      if (Test-Path -path $LocSource) {
        Copy-Item -Path $LocSource  -Destination $LocDestination -Force
      }
      else {
        $LocSource = $LocSource -replace '.2', '.1'
        if (Test-Path -path $LocSource) {
          Copy-Item -Path $LocSource  -Destination $LocDestination -Force
        }		
      }
    }
  }
  catch {
    Write-Output "Exception occured while copying local resource files"
  }
  copy $configPath $Global:configBackupPath #backup content first
  $content = Get-Content $configPath -raw
  $content = $content -replace "<add key=`"BaseURL`" value=`".*?`"", "<add key=`"BaseURL`" value=`"$BaseURL`""
  $content = $content -replace "<add key=`"LoginFlow`" value=`".*?`"", "<add key=`"LoginFlow`" value=`"$LoginFlow`""
  $content = $content -replace "<add key=`"AppTitle`" value=`".*?`"", "<add key=`"AppTitle`" value=`"$AppTitle`""
  $content = $content -replace "<add key=`"ViewJobs`" value=`".*?`"", "<add key=`"ViewJobs`" value=`"$ViewJobs`""
  $content = $content -replace "<add key=`"IdentityProvider`" value=`".*?`"", "<add key=`"IdentityProvider`" value=`"$IdentityProvider`""
  $content = $content -replace "<add key=`"SplashscreenBGColor`" value=`".*?`"", "<add key=`"SplashscreenBGColor`" value=`"$SplashscreenBGColor`""
  $content = $content -replace "<add key=`"AppPrimaryColor`" value=`".*?`"", "<add key=`"AppPrimaryColor`" value=`"$AppPrimaryColor`""
  $content = $content -replace "<add key=`"AppScreenStatusColor`" value=`".*?`"", "<add key=`"AppScreenStatusColor`" value=`"$AppScreenStatusColor`""
  $content = $content -replace "<add key=`"LocalizableLanguages`" value=`".*?`"", "<add key=`"LocalizableLanguages`" value=`"$LocalizableLanguages`""
  $content = $content -replace "<add key=`"AppCenterId`" value=`".*?`"", "<add key=`"AppCenterId`" value=`"$AppCenterId`""
  $content = $content -replace "<add key=`"EnableExamAudit`" value=`".*?`"", "<add key=`"EnableExamAudit`" value=`"$EnableExamAudit`""
  $content = $content -replace "<add key=`"IsExitEnable`" value=`".*?`"", "<add key=`"IsExitEnable`" value=`"$IsExitEnable`""
  $content = $content -replace "<add key=`"IsCommentDisabled`" value=`".*?`"", "<add key=`"IsCommentDisabled`" value=`"$IsCommentDisabled`""
  $content = $content -replace "<add key=`"AndroidScheme`" value=`".*?`"", "<add key=`"AndroidScheme`" value=`"$AndroidScheme`""
  Set-Content $configPath $content 
  
  # Copy App title to strings.xml
  $providername = $PackageName + '.fileprovider'
  $accounttype = $PackageName + '.droid'
  $stringcontent = Get-Content $StringsXMLSourcePath -raw
  $stringcontent = $stringcontent -replace "<string name=`"app_name`">.*?`</string>", "<string name=`"app_name`">$AppTitle)`</string>"
  $stringcontent = $stringcontent -replace "<string name=`"content_provider`">.*?`</string>", "<string name=`"content_provider`">$providername`</string>"
  $stringcontent = $stringcontent -replace "<string name=`"account_type`">.*?`</string>", "<string name=`"account_type`">$accounttype`</string>"
  Set-Content $StringsXMLSourcePath $stringcontent 
  
  $CurrentDir = $(get-location).Path
  $path = $CurrentDir | Split-Path | Split-Path 
  $AuthenticatorxmlResourceFilePath = Join-Path -Path $path "$AuthenticatorXMLSourcePath"
  [xml] $authenticatorXmlcontent = Get-Content $AuthenticatorxmlResourceFilePath  -raw
  $authenticatorXmlcontent.'account-authenticator'.accountType = $accounttype
  $authenticatorXmlcontent.save($AuthenticatorxmlResourceFilePath)
  
  $syncAdapterxmlResourceFilePath = Join-Path -Path $path "$SyncAdapterXMLSourcePath"
  [xml] $syncAdapterXmlcontent = Get-Content $syncAdapterxmlResourceFilePath  -raw
  $syncAdapterXmlcontent.'sync-adapter'.accountType = $accounttype
  $syncAdapterXmlcontent.'sync-adapter'.contentAuthority = $providername
  $syncAdapterXmlcontent.save($syncAdapterxmlResourceFilePath)
}

function Start-ApkProcess {
  [CmdletBinding()]
  param
  (
    [Parameter(Mandatory = $true)][string]$BaseURL,
    [Parameter(Mandatory = $true)][string]$VersionName,
    [Parameter(Mandatory = $true)][string]$GenericVersionCode,
    [Parameter(Mandatory = $true)][string]$AppTitle,
    [Parameter(Mandatory = $true)][string]$AndroidScheme,
    [Parameter(Mandatory = $true)][string]$PackageName,
    [Parameter(Mandatory = $true)][string]$SplashscreenBGColor,
    [Parameter(Mandatory = $true)][string]$AppPrimaryColor,
    [Parameter(Mandatory = $true)][string]$AppScreenStatusColor,
    [Parameter(Mandatory = $true)][string]$ndkDirectoryPath,
    [Parameter(Mandatory = $true)][string]$KeystoreFilePath,
    [Parameter(Mandatory = $true)][string]$BuildPath,
    [Parameter(Mandatory = $true)][string]$MSBuildPath,
    [Parameter(Mandatory = $true)][string]$CurrentDir,
    [Parameter(Mandatory = $true)][string]$AppDestinationPath,
    [Parameter(Mandatory = $true)][string]$AppSourcePath,
	[Parameter(Mandatory = $true)][string]$AppFormat
  )
  $appHost = $BaseURL.Replace("https://", "")
  $CleanParam = "/p:Configuration=Release /t:Clean"
  $BuildParams = "/p:AppVersion=$VersionName;AppVersionCode=$GenericVersionCode;AppName=`"$AppTitle`";AndroidScheme=`"$AndroidScheme`";Package=`"$PackageName`";AppIconName=appicon;SplashBGColor=$SplashscreenBGColor;AppPrimaryColor=$AppPrimaryColor;AppStatusColor=$AppScreenStatusColor;Configuration=Release /t:SignAndroidPackage /p:AndroidNdkDirectory=`"$ndkDirectoryPath`" /p:AndroidPackageFormat=$AppFormat /p:AndroidKeyStore=True"
  
  $FileExists = Test-Path $KeystoreFilePath
  If ($FileExists -eq $True)
    {
    cd $BuildPath
    $cleanOutput = Start-Process -FilePath $MSBuildPath -ArgumentList $CleanParam -NoNewWindow -PassThru -Wait
    $buildOutput = Start-Process -FilePath $MSBuildPath -ArgumentList $BuildParams -NoNewWindow -PassThru -Wait
    cd $CurrentDir    
    
    if ($buildOutput.ExitCode -eq 0)
      {      
	  if($AppFormat -eq "aab")
	  {
       Write-Output "$AppTitle AAB Generated Successfully at path $appDestinationPath"
       Copy-Item -Path $appSourcePath\$PackageName-Signed.aab -Destination $appDestinationPath\$PackageName-$VersionName-$GenericVersionCode.aab      
	  }
	  else
	  {
       Write-Output "$AppTitle APK Generated Successfully at path $appDestinationPath"
	   Copy-Item -Path $appSourcePath\$PackageName-Signed.apk -Destination $appDestinationPath\$PackageName-$VersionName-$GenericVersionCode.apk
       Copy-Item -Path $appSourcePath\$PackageName-Signed.apk -Destination $appDestinationPath\$PackageName-latest-$($GenericVersionCode.Substring(0,1)).apk	     
	  }
      }
    else 
      {			  
      #Adding this if in case of build fails we can see the output
      $buildOutput
      Write-Error "Failed To Generate $AppTitle APK"
      }	 
    }
  else 
    {
    Write-Error "The projectsangam.keystore file was not found at $KeystoreFilePath .Please copy keystore file at this location and try again!"
    }
  }

  $supportedAbis = @("aab","armeabi-v7a", "arm64-v8a", "x86", "x86_64")
  $abiValues = @("7","2", "3", "6", "7")  
  

$abiVersionCode = "02114000"
#minimum supported API level is 21
#14 means app supports from small to large screens
#$csProjFile = "MEC_Mobile\MEC_Mobile.Droid\MEC_Mobile.Droid.csproj"
#Debug mode
if ($Debug)
  {
  $Global:EnvironmentName = $env
  #get-config -containerName $ContainerName -ConnectionString $ConnectionString
  $ErrorActionPreference = "Stop"
  Get-BlobConfigFiles -ContainerName $ContainerName -SasToken $SasToken -EnvironmentName $EnvironmentName -ImageDestinationPath $ImageDestinationPath  -Root $Root -StorageAccountName $StorageAccountName 
  Update-AppConfig -Languages $Languages -StringResourceSourcePath $StringResourceSourcePath -StringResourceSourceEndPath $StringResourceSourceEndPath -StringResourceDestinationPath $StringResourceDestinationPath `
    -configPath $configPath -configBackupPath $configBackupPath -BaseURL $BaseURL -LoginFlow $LoginFlow -AppTitle $AppTitle `
    -ViewJobs $ViewJobs -IdentityProvider $IdentityProvider -SplashscreenBGColor $SplashscreenBGColor -AppPrimaryColor $AppPrimaryColor -AppScreenStatusColor $AppScreenStatusColor `
    -LocalizableLanguages $LocalizableLanguages -AppCenterId $AppCenterId -EnableExamAudit $EnableExamAudit -IsExitEnable $IsExitEnable -IsCommentDisabled $IsCommentDisabled -AndroidScheme $AndroidScheme -PackageName $PackageName `
    -StringsXMLSourcePath $StringsXMLSourcePath -AuthenticatorXMLSourcePath $AuthenticatorXMLSourcePath -SyncAdapterXMLSourcePath $SyncAdapterXMLSourcePath
  }

#Release mode
if($Release)
  {
  $ErrorActionPreference = "Stop"
  Get-BlobConfigFiles -ContainerName $ContainerName -SasToken $SasToken -EnvironmentName $EnvironmentName -ImageDestinationPath $ImageDestinationPath  -Root $Root -StorageAccountName $StorageAccountName 
  Update-AppConfig -Languages $Languages -StringResourceSourcePath $StringResourceSourcePath -StringResourceSourceEndPath $StringResourceSourceEndPath -StringResourceDestinationPath $StringResourceDestinationPath `
    -configPath $configPath -configBackupPath $configBackupPath -BaseURL $BaseURL -LoginFlow $LoginFlow -AppTitle $AppTitle `
    -ViewJobs $ViewJobs -IdentityProvider $IdentityProvider -SplashscreenBGColor $SplashscreenBGColor -AppPrimaryColor $AppPrimaryColor -AppScreenStatusColor $AppScreenStatusColor `
    -LocalizableLanguages $LocalizableLanguages -AppCenterId $AppCenterId -EnableExamAudit $EnableExamAudit -IsExitEnable $IsExitEnable -IsCommentDisabled $IsCommentDisabled -AndroidScheme $AndroidScheme -PackageName $PackageName `
    -StringsXMLSourcePath $StringsXMLSourcePath -AuthenticatorXMLSourcePath $AuthenticatorXMLSourcePath -SyncAdapterXMLSourcePath $SyncAdapterXMLSourcePath

  if($WithAllCPUs)
    {
    $Global:VersionName = $versionName
    $Global:GenericVersionCode = $versionCode

    #Generate the Build
    Start-ApkProcess -BaseURL $BaseURL -VersionName $VersionName -GenericVersionCode $GenericVersionCode -AppTitle $AppTitle -AndroidScheme $AndroidScheme -PackageName $PackageName -AppFormat $appFormat`
      -SplashscreenBGColor $SplashscreenBGColor -AppPrimaryColor $AppPrimaryColor -AppScreenStatusColor $AppScreenStatusColor -ndkDirectoryPath $ndkDirectoryPath `
      -KeystoreFilePath $KeystoreFilePath -BuildPath $BuildPath -MSBuildPath $MSBuildPath -CurrentDir $CurrentDir -AppDestinationPath $AppDestinationPath `
      -AppSourcePath $AppSourcePath
    }
  else
    {
    #Add AndroidSupportedAbis key to the csproj
    $csProjFile = (join-path $Root $csProjFile )
    [xml]$Project = Get-Content -Path $csProjFile
    $ns = New-Object System.Xml.XmlNamespaceManager -ArgumentList $Project.NameTable
    $ns.AddNamespace("ns", "http://schemas.microsoft.com/developer/msbuild/2003")
    $Config = $Project.SelectSingleNode("//ns:Project/ns:PropertyGroup[contains(@Condition, 'Release')]", $ns)
    if(-not $Config)
      {
      throw "Could not find configuration"
      }
    else
      {
      $keystoreFileName = Get-ChildItem $keyStoreFolder -name -recurse *.keystore
      $Global:KeystoreFilePath = Join-Path -Path "..\..\Deployment\SangamStore\$EnvironmentName" -ChildPath  $keystoreFileName
      $keyStorePathName = $keystoreFileName.split(".")[0].ToLower()
      $propertyGroup = $Project.CreateElement("AndroidSupportedAbis", $Project.DocumentElement.NamespaceURI)
      $Config.AppendChild($propertyGroup)
      $propertyGroup.InnerText = "armeabi"
      $Config["AndroidSigningKeyStore"].InnerText = $KeystoreFilePath
      $Config["AndroidSigningStorePass"].InnerText = $keyStorePathName
      $Config["AndroidSigningKeyAlias"].InnerText = $keyStorePathName
      $Config["AndroidSigningKeyPass"].InnerText = $keyStorePathName
      $Project.Save($csProjFile)

      # get versionName globally 
      $Global:VersionName = $versionName
	  $appFormat = "apk"
      For ($i = 0; $i -lt $supportedAbis.Length; $i++)
        {
        $abi = $supportedAbis[$i]		
		$abiVersionCode = $abiVersionCode -replace "^.", $abiValues[$i]
        $abiVersionCode = $abiVersionCode.Substring(0, $abiVersionCode.Length - $versionCode.Length)
        $abiVersionCode = $abiVersionCode + $versionCode
        # get VersionCode globally 
        $Global:GenericVersionCode = $abiVersionCode
		if($abi -eq "aab")
		{ 
		  #create aab file only if CreateAAB is true in config.
		  if($CreateAAB.ToLower() -eq "false")
		  {
		    continue
		  }
         	
		  $Config["AndroidPackageFormat"].InnerText = "aab"
		  $appFormat = "aab"
		  $propertyGroup.InnerText = "armeabi-v7a;x86;x86_64;arm64-v8a"
		  $Project.Save($csProjFile)       
		}
		else
		{	

          #We creat only 2 series apk along with aab file for testing purpose.
          if($CreateAAB.ToLower() -eq "true" -and $abi -ne "armeabi-v7a")
		  {            
		    continue
		  }

          $Config["AndroidPackageFormat"].InnerText = "apk"	
		  $appFormat = "apk"		  
		  $propertyGroup.InnerText = $abi       
		  $Project.Save($csProjFile)
		}		
        #Generate the Build
        Start-apkprocess -BaseURL $BaseURL -VersionName $VersionName -GenericVersionCode $GenericVersionCode -AppTitle $AppTitle -AndroidScheme $AndroidScheme -PackageName $PackageName -AppFormat $appFormat `
          -SplashscreenBGColor $SplashscreenBGColor -AppPrimaryColor $AppPrimaryColor -AppScreenStatusColor $AppScreenStatusColor -ndkDirectoryPath $ndkDirectoryPath `
          -KeystoreFilePath $KeystoreFilePath -buildPath $BuildPath -msBuildPath $MSBuildPath -currentDir $CurrentDir -appDestinationPath $appDestinationPath `
          -appSourcePath $appSourcePath
        }
      }
    }
  }

#Bulk create mode
if($CreateAllAPKs)
  {
  $appsCSVFilePath = "..\AppNamesAndVersions\AppNamesWithVersions.csv"
  $allapps = import-csv $appsCSVFilePath
  ForEach ($app in $allapps)
    {
    For ($i = 0; $i -lt $supportedAbis.Length; $i++) 
      {
      $abi = $supportedAbis[$i]
      $env = $($app.AppNameFromCSV)
      $versionName = $($app.VersionNameFromCSV)
      $versionCode = $($app.VersionCodeFromCSV)
      $abiVersionCode = $abiVersionCode -replace "^.", $abiValues[$i]
      $abiVersionCode = $abiVersionCode.Substring(0, $abiVersionCode.Length - $versionCode.Length)
      $abiVersionCode = $abiVersionCode + $versionCode
      $Global:VersionName = $versionName
      $Global:GenericVersionCode = $abiVersionCode
      $Global:EnvironmentName = $env
      #get-config -containerName $ContainerName -ConnectionString $ConnectionString
      $ErrorActionPreference = "Stop"
      Get-BlobConfigFiles -ContainerName $ContainerName -SasToken $SasToken -EnvironmentName $EnvironmentName -ImageDestinationPath $ImageDestinationPath  -Root $Root -StorageAccountName $StorageAccountName
      Update-AppConfig -Languages $Languages -StringResourceSourcePath $StringResourceSourcePath -StringResourceSourceEndPath $StringResourceSourceEndPath -StringResourceDestinationPath $StringResourceDestinationPath `
      -configPath $configPath -configBackupPath $configBackupPath -BaseURL $BaseURL -LoginFlow $LoginFlow -AppTitle $AppTitle `
      -ViewJobs $ViewJobs -IdentityProvider $IdentityProvider -SplashscreenBGColor $SplashscreenBGColor -AppPrimaryColor $AppPrimaryColor -AppScreenStatusColor $AppScreenStatusColor `
      -LocalizableLanguages $LocalizableLanguages -AppCenterId $AppCenterId -EnableExamAudit $EnableExamAudit -IsExitEnable $IsExitEnable -IsCommentDisabled $IsCommentDisabled -AndroidScheme $AndroidScheme -PackageName $PackageName `
      -StringsXMLSourcePath $StringsXMLSourcePath -AuthenticatorXMLSourcePath $AuthenticatorXMLSourcePath -SyncAdapterXMLSourcePath $SyncAdapterXMLSourcePath

      $propertyGroup.InnerText = $abi
      $Project.Save($csProjFile)

      #Generate the Build
      Start-apkprocess -BaseURL $BaseURL -VersionName $VersionName -GenericVersionCode $GenericVersionCode -AppTitle $AppTitle -AndroidScheme $AndroidScheme -PackageName $PackageName -AppFormat $appFormat `
        -SplashscreenBGColor $SplashscreenBGColor -AppPrimaryColor $AppPrimaryColor -AppScreenStatusColor $AppScreenStatusColor -ndkDirectoryPath $ndkDirectoryPath `
        -KeystoreFilePath $KeystoreFilePath -buildPath $BuildPath -msBuildPath $MSBuildPath -currentDir $CurrentDir -appDestinationPath $appDestinationPath `
        -appSourcePath $appSourcePath
      }
    }
  }