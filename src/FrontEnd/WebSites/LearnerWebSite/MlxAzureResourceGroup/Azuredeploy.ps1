Clear-Host
$root = $psscriptroot
$StartTime = Get-Date
$dacpacPackagePath = $root + "\MlxDatabase.dacpac"
$template = Join-Path $root -childpath "\ProvisionResources.json"
$parametersfile = Join-Path $root -childpath "\parameters.json"
$DeploymentName = "SangamDeployment"
$AzRMversion = "6.13.1"
$sqlPackagePath = "C:\Program Files\Microsoft SQL Server\150\DAC\bin\SqlPackage.exe"
#Validate if sqlpackage exists at the location, else download and install from path
if(!(Test-Path -Path $sqlPackagePath)) { Write-Host "SqlPackage.exe file does not exist in the location $SqlPackagePath. Please verify the path or download and install SQLPackage at the link: https://docs.microsoft.com/en-us/sql/tools/sqlpackage-download?view=sql-server-2017 " -ForegroundColor Red ; Break}
#Function to Login and set azure context.
function AzureUserContext {
  Clear-AzureRmContext -Scope CurrentUser -Force
  $Login = Login-AzureRmAccount
  Write-Host "Authenticating to Azure Portal..."
  $SubscriptionId = Get-AzureRmSubscription | Select Name, ID |   Out-GridView -OutputMode Single  -Title "Please select the Azure Subscription"
  Write-Host "Selected Subscription " -NoNewline; Write-Host "$($SubscriptionId.Name)" -ForegroundColor Yellow
  $TenantId = Get-AzureRmTenant | Select ID | Out-GridView -OutputMode Single  -Title "Please select Tenant ID"
  Write-Host "Selected Tenant " -NoNewline; Write-Host "$($TenantId.ID)" -ForegroundColor Yellow
  Set-AzureRmContext -SubscriptionId $SubscriptionId.Id -Tenant $TenantId.Id | Out-Null
  $SelectedResourceGroup = (Get-AzureRmResourceGroup | Select-Object ResourceGroupName,Location | Out-GridView -OutputMode Single  -Title "Please select Resource Group Name")
  $ResourceGroup = $SelectedResourceGroup.ResourceGroupName
  $Location = $SelectedResourceGroup.Location
  $User = Get-AzureRmADUser -UserPrincipalName $Login.Context.Account.Id -ErrorAction SilentlyContinue
  $Value = "" | Select-Object -Property User,ResourceGroup,Location
  If($User.UserPrincipalName)
  {
    $Value.User = $User.UserPrincipalName
    try { New-AzureRmRoleAssignment -UserPrincipalName $User.UserPrincipalName -RoleDefinitionName "User Access Administrator" -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue }
    catch {Read-host 'Please add the User role assignment "User Access Administrator" on resource group and Press Enter'}
  }
  Elseif(!$User)
  {
    $User = ($Login.Context.Account.Id.Replace("@",'_'))
    $ADUser = Get-AzureRmADUser | where {$_.UserPrincipalName -match $User}
    $Value.User = $ADUser.UserPrincipalName
    Try {New-AzureRmRoleAssignment -UserPrincipalName $ADUser.UserPrincipalName -RoleDefinitionName "User Access Administrator" -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue}
    Catch { Read-host 'Please add the User role assignment "User Access Administrator" on resource group and Press Enter'}
  }
  Else
  {
    Write-host '`nUnable to set the "User Access Administrator" role assignment to Resourcegroup $ResourceGroup.' -ForegroundColor Red 
    Read-host 'Please add the User role assignment "User Access Administrator" on resource group and Press Enter'
    $Value.User = $Login.Context.Account.Id
  }
  $Value.ResourceGroup = $ResourceGroup
  $Value.Location = $Location
  return $Value        
}
#function to catch Exception
Function Get-Exception {
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
    [string]$Exceptiontype,
    [string]$exceptionmessage
  )
  Write-Host "Caught an exception:" -ForegroundColor Red
  Write-Host "Exception Type: $Exceptiontype" -ForegroundColor Red
  Write-Host "Exception Message: $exceptionmessage" -ForegroundColor Red
  Break;    
}
#get-powershellmodule function to validate the PowerShell AzureRM module version. If module does not exist, install module with specific version
Function get-powershellmodule {
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
    [string]$version
  )
  #Check if the AzureRM is already installed on the machine.
  Try { 
    $module = Get-InstalledModule -Name AzureRM -AllVersions -ErrorAction SilentlyContinue
    #If azureRM module is not installed, Install required version of module and load it.
    If(!$module)
    {
      Write-Host "`n`n`n`n`nAzureRM Powershell module does not exist. Installing module now." -ForegroundColor Yellow
      Install-Module -Name AzureRM -RequiredVersion $version -Force -Scope CurrentUser
      Import-Module -Name AzureRM -Force | Out-Null
    }
    elseIf ($module.version -lt $version) 
    { 
      Write-Host "`n`n`n`n`nUpdating AzureRM Powershell module." -ForegroundColor Green 
      Get-Module -Name AzureRM | Update-Module -RequiredVersion $version -Force  | out-null
    }
    #Load module, if not loaded.
    If (!(Get-module AzureRM)) {  Import-Module -Name AzureRM -Force | Out-Null }
  }
  Catch
  { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
}
#Take input from user for Fresh or update deployment
function get-deploymenttype{
  $caption = "Confirm the action!"
  $depmessage = "Select the deployment type."
  $Initial = new-Object System.Management.Automation.Host.ChoiceDescription "&New Deployment", "help"
  $Update = new-Object System.Management.Automation.Host.ChoiceDescription "&Update Deployment", "help"
  $depchoice = [System.Management.Automation.Host.ChoiceDescription[]]($Initial, $Update)
  $depAnswer = $host.ui.PromptForChoice($caption, $depmessage, $depchoice, 1)
  If ($depAnswer -eq 0)
  {
    $task = "Fresh"
    Write-Host "`n`n`n`n`n`nYou have selected New deployment" -ForegroundColor Green
  }
  else
  {
    $task = "Update"
    Write-Host "You have selected Update deployment" -ForegroundColor Green
  }
  return $task
}
#Get the parameters from the Parameters Json file
function get-parameters{
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
  [string]$parametersfile )
  Try { $getparameters = (Get-Content -Raw -Path $parametersfile | ConvertFrom-Json) }
  catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
  return $getparameters
}
#get the identity type like Aadhaar, AzureADB2C, Phone, LinkedIn, AzureAD, Kaizala
function get-identitytype{
  $EnvMessage = "Select the identity type."
  #$Aadhaar = new-Object System.Management.Automation.Host.ChoiceDescription "&Aadhaar", "help"
  $Phone = new-Object System.Management.Automation.Host.ChoiceDescription "&Phone", "help"
  #$LinkedIn = new-Object System.Management.Automation.Host.ChoiceDescription "&LinkedIn", "help"
  $AzureADB2C = new-Object System.Management.Automation.Host.ChoiceDescription "&Social identities", "help"
  $AzureAD = new-Object System.Management.Automation.Host.ChoiceDescription "Azure Active &Directory", "help"
  #$Kaizala = new-Object System.Management.Automation.Host.ChoiceDescription "&Kaizala", "help"
  $EnvChoice = [System.Management.Automation.Host.ChoiceDescription[]]($AzureADB2C,$Phone, $AzureAD)
  $EnvAnswer = $host.ui.PromptForChoice($caption, $EnvMessage, $EnvChoice, 0)
  If ($EnvAnswer -eq 0) { $Environment = "AzureADB2C";Write-Host "Selected identity type: Social identities`n" -ForegroundColor Green }
  elseif ($EnvAnswer -eq 1) { $Environment = "Phone"; Write-Host "Selected identity type: Phone`n" -ForegroundColor Green}
  elseif ($EnvAnswer -eq 2) { $Environment = "AzureAD"; Write-Host "Selected identity type: Azure Active Directory`n" -ForegroundColor Green}
  return $Environment
}
#create a new KeyVault for Fresh deployment.
function CreateKeyVault{
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
    [string]$ResourceGroup,
    [string]$ResourceGroupLocation,
    [string]$webSiteName
  )
  $AzKeyVaultLocations = (Get-AzureRmLocation | Where-Object {$_.Providers -eq "Microsoft.KeyVault"}| Select-Object Location)
  If($ResourceGroupLocation -in $AzKeyVaultLocations.Location)
  {
    $AzKeyVaultLocation = $ResourceGroupLocation
  }
  else
  {
    Write-Host "KeyVault Provider is not supported in the ResourceGroup location: $ResourceGroupLocation. Please select one of the locations from the list"
    $AzKeyVaultLocation = ($AzKeyVaultLocations | Out-GridView -OutputMode Single  -Title "Please select a KeyVault provider Azure Location")
  }
  If($webSiteName.Length > 14){$keyVaultName = $webSiteName.Substring(0,14) +"-kv"} else {$keyVaultName = $webSiteName +"-kv"}
  $kv = Get-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue
  #If Keyvault does not exist, create a new key vault.
  if (!$kv)
  {
    Write-Host "Creating New KeyVault : $KeyVaultName" -ForegroundColor Green
    Try {
      $Nkv = New-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -Location $AzKeyVaultLocation -EnabledForTemplateDeployment -EnabledForDeployment
      If ($Nkv) 
      { 
        $kv = Get-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $ResourceGroup
      }
    }
    Catch
    { 
      Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)
    } 
  }  
  return $keyVaultName
}
#Function to validate the Password (Match the string else re-type function)
function PasswordValidation {
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
  [string] $Message)
  $pwd1 = Read-Host "Enter $Message Password." -AsSecureString
  $pwd2 = Read-Host "Re-enter $Message Passowrd" -AsSecureString
  $pwd1_text = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($pwd1))
  $pwd2_text = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($pwd2))
  if ($pwd1_text -eq $pwd2_text)
  {
    Return $pwd1
  }
  else
  {
    Write-Host "$Message Password strings do not Match! Retry" -ForegroundColor Red
    Passwordvalidation -Message $Message
  }
}
#Capture inputs from user for fresh deployment and set default variables
function inputparameters{
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
    [string] $ResourceGroup,
    [string] $webSiteName,
    [string] $parametersfile,
    [string] $ResourceGroupLocation,
    [String] $Environment,
    [String] $UserAccount
  )
  Write-Host "Capturing the inputs for deployment.`n" -ForegroundColor Green 
  $AppSetting_AppTitle_Value = "Sangam Web Application"    
  $NAvalue = "NA" | ConvertTo-SecureString -AsPlainText -Force
  #Setting the default secrets to NA
  $LogsSASUrl = $AadhaarExternalAuthClientSecret =$PhoneExternalAuthClientSecret = $LinkedInExternalAuthClientSecret = $AzureADB2CExternalAuthClientSecret = $AzureADExternalAuthClientSecret = $KaizalaExternalAuthClientSecret = $NAvalue
  $administratorLogin = ConvertTo-SecureString (-join ((48..57) + (97..122) | Get-Random -Count 8 | ForEach-Object { [char]$_ })) -AsPlainText -Force
  $administratorLoginPassword = ConvertTo-SecureString (-join (((97..122) + (65..90) + (48..57) + 33 + (35..38) + (40..46) | Get-Random -Count 10) | ForEach-Object { [char]$_ })) -AsPlainText -Force
  $databasePassword = ConvertTo-SecureString (-join (((97..122) + (65..90) + (48..57) + 33 + (35..38) + (40..46) | Get-Random -Count 10) | ForEach-Object { [char]$_ })) -AsPlainText -Force
  Write-Host "Enter the Telemetry token " -NoNewline; Write-Host "obtained from Sangam team" -NoNewline -ForegroundColor Yellow; Write-Host " :" -NoNewline; $TelemetrySASToken = ConvertTo-SecureString  (Read-Host) -AsPlainText -Force
  Write-Host "Enter the Error Traces token " -NoNewline; Write-Host "obtained from Sangam team" -NoNewline -ForegroundColor Yellow; Write-Host " :" -NoNewline; $ErrorTracesSASToken = ConvertTo-SecureString  (Read-Host) -AsPlainText -Force
  Write-Host "Enter the Publish Data string " -NoNewline; Write-Host "obtained from Sangam team" -NoNewline -ForegroundColor Yellow; Write-Host " :" -NoNewline; $PublishDataUniqueGUID = Read-Host
  #Based on the identity type, please capture the required authentication parameters.
  switch ($Environment.tolower()) {
    aadhaar {
      $AppSetting_idpSelection_Value = 0
      [string] $AadhaarExternalAuthClientId = (Read-Host "Enter the Client ID")
      $AadhaarExternalAuthClientSecret = Read-Host "Enter the Client Secret." -AsSecureString
    }
    azureadb2c {
      $AppSetting_idpSelection_Value = 1
      [string] $AzureADB2CExternalAuthClientId = (Read-Host "Enter the Client ID")
      [SecureString] $AzureADB2CExternalAuthClientSecret = Read-Host "Enter the Client Secret." -AsSecureString
      [string] $AzureADB2CExternalAuthTenant = (Read-Host "Enter the Tenant Name")
      [string] $AzureADB2CExternalAuthPolicy = (Read-Host "Enter the Policy Name")
      $AppSetting_ida_AuthTenant_Value = $AzureADB2CExternalAuthTenant
      $AppSetting_ida_AuthClientId_Value = $AzureADB2CExternalAuthClientId
    }
    phone {
      $AppSetting_idpSelection_Value = 2
      [string] $PhoneExternalAuthClientId = (Read-Host "Enter the Client ID")
      $PhoneExternalAuthClientSecret = Read-Host "Enter the Client Secret." -AsSecureString
      $AppSetting_ida_AuthTenant_Value = ""
      $AppSetting_ida_AuthClientId_Value = $PhoneExternalAuthClientId
    }
    linkedin {
      $AppSetting_idpSelection_Value = 3
      [string] $LinkedInExternalAuthClientId = (Read-Host "Enter the Client ID")
      $LinkedInExternalAuthClientSecret = Read-Host "Enter the Client Secret." -AsSecureString
    }
    azuread {
      $AppSetting_idpSelection_Value = 4
      [string] $AzureADExternalAuthClientId = (Read-Host "Enter the Client ID")
      $AzureADExternalAuthClientSecret = Read-Host "Enter the Client Secret." -AsSecureString
      [string] $AzureADExternalAuthTenant = (Read-Host "Enter the Tenant Name")
      [string] $AzureADExternalAuthTenantId = (Read-Host "Enter the Tenant ID")
      [string] $AppSetting_ida_AuthClientId_Value = $AzureADExternalAuthClientId
      $AppSetting_ida_AuthTenant_Value = $AzureADExternalAuthTenant
    }
    kaizala {
      $AppSetting_idpSelection_Value = 5
      [string] $KaizalaExternalAuthClientId = (Read-Host "Enter the Client ID")
      $KaizalaExternalAuthClientSecret = Read-Host "Enter the Client Secret." -AsSecureString
    }
  }
  #Create new keyvault for fresh installation.
  $keyVaultName = CreateKeyVault -ResourceGroup $ResourceGroup -ResourceGroupLocation $ResourceGroupLocation -webSiteName $webSiteName
  #Setting the Azure Keyvault secrets to Keyvault
  Try {
    Write-Host "`nUpdating the Key vault secrets..." -ForegroundColor Green
    #Setting permissions to newly created key vault.
    Try { Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -UserPrincipalName $UserAccount -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get }
    Catch {Read-host 'Please add Access policies to your account on Key vault - Secrets (get,list,set),certificates (create,get) and press Enterkey.. '}
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'administratorLogin' -SecretValue $administratorLogin | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'administratorLoginPassword' -SecretValue $administratorLoginPassword | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'databasePassword' -SecretValue $databasePassword | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'TelemetrySASToken' -SecretValue $TelemetrySASToken | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'ErrorTracesSASToken' -SecretValue $ErrorTracesSASToken | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LogsSASUrl' -SecretValue $LogsSASUrl  | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'AadhaarExternalAuthClientSecret' -SecretValue $AadhaarExternalAuthClientSecret | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'PhoneExternalAuthClientSecret' -SecretValue $PhoneExternalAuthClientSecret | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LinkedInExternalAuthClientSecret' -SecretValue $LinkedInExternalAuthClientSecret | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'AzureADB2CExternalAuthClientSecret' -SecretValue $AzureADB2CExternalAuthClientSecret | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'AzureADExternalAuthClientSecret' -SecretValue $AzureADExternalAuthClientSecret | Out-Null
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'KaizalaExternalAuthClientSecret' -SecretValue $KaizalaExternalAuthClientSecret | Out-Null
  }
  Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
  Write-Host "Key vault secrets updated. Creating parameters file.." -ForegroundColor Green
  $keyvaultreference = (Get-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $Resourcegroup).ResourceId
  If($AppSetting_idpSelection_Value -eq "1") {$AppSetting_ida_AuthSignInPolicyId_Value= $AzureADB2CExternalAuthPolicy} else {$AppSetting_ida_AuthSignInPolicyId_Value = ""}
  If($webSiteName.Length > 14){$trimwebsitename = $webSiteName.Substring(0,14)} else {$trimwebsitename = $webSiteName}
  #setting deafult variables based on websitename (Parameters in Parametersjson file).
  $hostingPlanName = $trimwebsitename +"-asp"
  $DatabaseName = $trimwebsitename + "-db" 
  $stagingDatabaseName = $trimwebsitename +"-stagedb"
  # A Media Services account name is all lowercase letters or numbers with no spaces, and is 3 to 24 characters in length.
  $mediaServicesAccountName = $trimwebsitename + "ams"
  #3-24	Lowercase	Alphanumeric
  $DefaultStorageAccountName = $trimwebsitename + "storage"
  $sqlserverName =$trimwebsitename + "-sqlsrv"
  $skuCapacity = 1
  $skuName = "S1"
  $collation = "SQL_Latin1_General_CP1_CI_AS"
  $edition = "Standard"
  $maxSizeBytes = "268435456000"
  $createUpdateProduction = "true"
  $requestedServiceObjectiveName = "S0"
  $AppSetting_ida_Realm_Value = "https://"+$webSiteName+".azurewebsites.net/"
  $Staging_ida_Realm_Value = "https://"+$webSiteName+"-staging.azurewebsites.net/"
  $AppSetting_ida_AudienceUri_Value = "https://"+$webSiteName+".azurewebsites.net/"
  $Staging_ida_AudienceUri_Value = "https://"+$webSiteName+"-staging.azurewebsites.net/"
  $AppSetting_Features_EmailOnRegistration_Value = "false"
  $AppSetting_Features_DisableAutoCertificateFeature_Value = "false"
  $AppSetting_siteRoot_Value = "https://"+$webSiteName+".azurewebsites.net/"
  $Staging_siteRoot_Value = "https://"+$webSiteName+"-staging.azurewebsites.net/"
  $AppSetting_Features_ForceProfileOnSignIn_Value = "true"
  $AppSetting_Features_CustomHomeTitle_Value = $AppSetting_AppTitle_Value
  $AppSetting_BannerTitle_Value = $AppSetting_AppTitle_Value
  $AppSetting_BannerBgImage_Value = ""
  $AppSetting_contentSelection_Value = 0
  $AppSetting_Features_InstitutionTypeNames_Value = "Organization,Organization,Categories,Category,courses,course"
  $AppSetting_Audience_Value = "https://"+$webSiteName+".azurewebsites.net/"
  $Staging_Audience_Value = "https://"+$webSiteName+"-staging.azurewebsites.net/"
  $AppSetting_ida_AuthAadInstance_Value = "https://login.microsoftonline.com/{0}/v2.0/.well-known/openid-configuration?p={1}"
  $AppSetting_KeyVaultCertificateUrl_Value = ""
  $AppSetting_KeyVaultSecretUrl_Value = ""
  $AppSetting_KeyVaultKeysUrl_Value = ""
  $AppSetting_KeyVaultCertThumbprint_Value = ""
  $AppSetting_LanguagesSupported = "en-US"
  $DefaultStorageAccountType = "Standard_LRS"
  $MultiTenantEnabled = "False"
  #Validate if ResourceGroup location supports Azure SQL resource provider
  $sqlLocations = (Get-AzureRmLocation | Where-Object {$_.Providers -eq "Microsoft.Sql"}| Select-Object Location)
  If($ResourceGroupLocation -in $sqlLocations.Location)
  { 
    $sqlserverLocation = $ResourceGroupLocation
  }
  else
  {
    Write-Host "SQL Provider is not supported in the ResourceGroup location: $ResourceGroupLocation. Please select one of the regions from the list"
    $sqlserverLocation = ($sqlLocations | Out-GridView -OutputMode Single  -Title "Please select SQL Server Location")
  }
  $AppSetting_Features_ShowCookiesBanner_Value = "False"
  $AppInsightsAutoscaleSettingsName = $trimwebsitename +"-autoscale"
  $AppSetting_CertificateTemplate_Value = ""
  $AppSetting_Features_DeploymentName_Value = $DeploymentName

  #Create Json Paramters file with the captured inputs and the default variables.
  @{'$schema' = "https://schema.management.azure.com/schemas/2015-01-01/deploymentParameters.json#"; contentVersion = "1.0.0.0"; parameters = @{`
      "AppSetting_ida:AuthSignInPolicyId_Value" = @{value = $AppSetting_ida_AuthSignInPolicyId_Value;};`
      AppSetting_KeyVaultCertificateUrl_Value = @{value = $AppSetting_KeyVaultCertificateUrl_Value;};`
      administratorLogin = @{reference = @{keyVault = @{ id = $keyvaultreference;};secretName = "administratorLogin"}};`
      administratorLoginPassword = @{reference = @{keyVault = @{ id = $keyvaultreference;};secretName = "administratorLoginPassword"}};`
      AppInsightsAutoscaleSettingsName = @{value = $AppInsightsAutoscaleSettingsName;};`
      AppSetting_AppTitle_Value = @{value = $AppSetting_AppTitle_Value;};`
      AppSetting_Audience_Value = @{value = $AppSetting_Audience_Value;};`
      AppSetting_BannerBgImage_Value = @{value = $AppSetting_BannerBgImage_Value;};`
      AppSetting_BannerTitle_Value = @{value = $AppSetting_BannerTitle_Value;};`
      AppSetting_CertificateTemplate_Value = @{value = $AppSetting_CertificateTemplate_Value;};`
      AppSetting_contentSelection_Value = @{value = $AppSetting_contentSelection_Value;};`
      AppSetting_DiagnosticLogsSASUrl_Value = @{reference = @{keyVault = @{ id = $keyvaultreference;};secretName = "LogsSASUrl"}};`
      "AppSetting_Features:CustomHomeTitle_Value" = @{value = $AppSetting_Features_CustomHomeTitle_Value;};`
      "AppSetting_Features:DeploymentName_Value" = @{value = $AppSetting_Features_DeploymentName_Value;};`
      "AppSetting_Features:DisableAutoCertificateFeature_Value" = @{value = $AppSetting_Features_DisableAutoCertificateFeature_Value;};`
      "AppSetting_Features:EmailOnRegistration_Value" = @{value = $AppSetting_Features_EmailOnRegistration_Value;};`
      "AppSetting_Features:ForceProfileOnSignIn_Value" = @{value = $AppSetting_Features_ForceProfileOnSignIn_Value;};`
      "AppSetting_Features:InstitutionTypeNames_Value" = @{value = $AppSetting_Features_InstitutionTypeNames_Value;};`
      "AppSetting_Features:ShowCookiesBanner_Value" = @{value = $AppSetting_Features_ShowCookiesBanner_Value;};`
      "AppSetting_ida:AudienceUri_Value" = @{value = $AppSetting_ida_AudienceUri_Value;};`
      "AppSetting_ida:AuthAadInstance_Value" = @{value = $AppSetting_ida_AuthAadInstance_Value;};`
      "AppSetting_ida:AuthClientId_Value" = @{value = $AppSetting_ida_AuthClientId_Value;};`
      "AppSetting_ida:AuthTenant_Value" = @{value = $AppSetting_ida_AuthTenant_Value;};`
      "AppSetting_ida:Realm_Value" = @{value = $AppSetting_ida_Realm_Value;};`
      AppSetting_idpSelection_Value = @{value = $AppSetting_idpSelection_Value;};`
      AppSetting_KeyVaultCertThumbprint_Value = @{value = $AppSetting_KeyVaultCertThumbprint_Value;};`
      AppSetting_KeyVaultKeysUrl_Value = @{value = $AppSetting_KeyVaultKeysUrl_Value;};`
      AppSetting_KeyVaultSecretUrl_Value = @{value = $AppSetting_KeyVaultSecretUrl_Value;};`
      AppSetting_LanguagesSupported = @{value = $AppSetting_LanguagesSupported;};`
      AppSetting_siteRoot_Value = @{value = $AppSetting_siteRoot_Value;};`
      AuthenticationParameters = @{value = switch ($AppSetting_idpSelection_Value) {
          0 {
            @{"Aadhaar" = @{AadhaarExternalAuthClientId = $AadhaarExternalAuthClientId;AadhaarExternalAuthClientSecretvalue = ""}}
                
          }
          1 {
            @{"Email" = @{AzureADB2CExternalAuthClientId = $AzureADB2CExternalAuthClientId;AzureADB2CExternalAuthTenant = $AzureADB2CExternalAuthTenant;AzureADB2CExternalAuthPolicy = $AzureADB2CExternalAuthPolicy;AzureADB2CExternalAuthClientSecretvalue = ""}}
                
          }
          2 {
            @{"Phone" = @{PhoneExternalAuthClientId = $PhoneExternalAuthClientId;PhoneExternalAuthClientSecretvalue = ""}}
          }   
          3 {
            @{"LinkedIn" = @{LinkedInExternalAuthClientId = $LinkedInExternalAuthClientId; LinkedInExternalAuthClientSecretvalue = ""}}
             
          }
          4 {
            @{"AzureAD" = @{AzureADExternalAuthClientId = $AzureADExternalAuthClientId; AzureADExternalAuthTenant = $AzureADExternalAuthTenant; AzureADExternalAuthTenantId = $AzureADExternalAuthTenantId; AzureADExternalAuthClientSecretvalue = ""}}
          }
          5 {
            @{"Kaizala" = @{KaizalaExternalAuthClientId = $KaizalaExternalAuthClientId; KaizalaExternalAuthClientSecretvalue = ""}}
          }
      }};`
      collation = @{value = $collation;};`
      createUpdateProduction = @{value = $createUpdateProduction;};`
      databaseName = @{value = $databaseName;};`
      databasePassword = @{reference = @{keyVault = @{ id = $keyvaultreference;};secretName = "databasePassword"}};`
      DefaultStorageAccountName = @{value = $DefaultStorageAccountName;};`
      DefaultStorageAccountType = @{value = $DefaultStorageAccountType;};`
      edition = @{value = $edition;};`
      hostingPlanName = @{value = $hostingPlanName ;};`
      keyVaultName = @{value = $keyVaultName;};`
      maxSizeBytes = @{value = $MaxSizeBytes;};`
      mediaServicesAccountName = @{value = $mediaServicesAccountName;};`
      MultiTenantEnabled = @{value = $MultiTenantEnabled;};`
      PublishDataUniqueGUID = @{value = $PublishDataUniqueGUID;};`
      requestedServiceObjectiveName = @{value = $requestedServiceObjectiveName;};`
      skuCapacity = @{value = $skuCapacity;};`
      skuName = @{value = $skuName;};`
      sqlserverLocation = @{value = $sqlserverLocation;};`
      sqlserverName = @{value = $sqlserverName;};`
      Staging_Audience_Value = @{value = $Staging_Audience_Value;};`
      "Staging_ida:AudienceUri_Value" = @{value = $Staging_ida_AudienceUri_Value;};`
      "Staging_ida:Realm_Value" = @{value = $Staging_ida_Realm_Value;};`
      Staging_siteRoot_Value = @{value = $Staging_siteRoot_Value;};`
      stagingDatabaseName = @{value = $stagingDatabaseName;};`
  webSiteName = @{value = $webSiteName;}}}`
  | ConvertTo-Json -Depth 100 | Out-File -FilePath $parametersfile -Force
}
#Function to validate the Website name availability.
function validatewebsitename {
  $response = $null
  $websitename = Read-Host "Please input the WebSite Name (E.g. contoso. Final URL would be contoso.azurewebsites.net)" 
  $url = "https://$websitename.azurewebsites.net"
  Try {
    $response = Invoke-WebRequest -Uri $url -UseBasicParsing 
    If($response)
    {
      Write-Host "$url is already in use. Try a different website name." -ForegroundColor Red
      validatewebsitename
    }
  }
  Catch
  {
    Write-Host "`nComplete Website URL is $url" -ForegroundColor Green
    return $websitename
  }
}
#Function to deploy resource group using template and Parameters file
function deploy {
  [cmdletbinding()]
  Param(
    [Parameter(Mandatory=$true)][string]$resourceGroup,
    [Parameter(Mandatory=$true)][string]$DeploymentName,
    [Parameter(Mandatory=$true)][string]$template,
    [Parameter(Mandatory=$true)][string]$task,
    [Parameter(Mandatory=$true)][string]$parametersfile,
    [Parameter(Mandatory=$false)][string]$sqlPackagePath,
    [Parameter(Mandatory=$false)][string]$adminEmailAddress,
    [Parameter(Mandatory=$false)][string]$dacpacPackagePath,
    [String] $UserAccount,
    [String] $externalpublicIP
  )    
  Try
  {
    #Setting default values for artifactsLocation and artifactsLocationSasToken
    $artifactsLocationSasToken = "NA" | ConvertTo-SecureString -AsPlainText -Force
    $artifactsLocation = "NA"
    $Deployment = New-AzureRmResourceGroupDeployment -ResourceGroupName $ResourceGroup -Name $DeploymentName -TemplateFile $template -TemplateParameterFile $parametersfile -artifactsLocation $artifactsLocation -artifactsLocationSasToken $artifactsLocationSasToken -Verbose
  }
  Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
  Try { $getParameters = get-Parameters -parametersfile $parametersfile}
  Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
  $webSiteName = ($getparameters).parameters.webSiteName.value
  #Based on the deployment status, If succeeded and if deployment is Fresh, proceed with Website and SQL post deployment
  If (($Deployment.ProvisioningState -eq 'Succeeded') -and ($task -eq "Fresh"))
  {
    Write-Host "`nDeployment is successfully completed, proceeding with the post-deployment steps." -ForegroundColor Green
    Try{ update-webdeploy -resourceGroup $resourceGroup -parametersfile $parametersfile -UserAccount $UserAccount -task $task }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
    Try{ sqldbpublish -resourceGroup $resourceGroup -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -parametersfile $parametersfile -UserAccount $UserAccount -externalpublicIP $externalpublicIP }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
    Write-Host "`nSwapping the webapp staging slot with production...`n"
    Try { Switch-AzureRmWebAppSlot -ResourceGroupName $ResourceGroup -Name $webSiteName -SourceSlotName "Staging" -DestinationSlotName "Production" }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
    Write-output 'starting to enable  HTTP 2.0 version and HTTPs only on Web App and App Service...'
    Enable-http2https -ResourceGroup $resourceGroup
    Write-output 'Completed enabling  HTTP 2.0 version and HTTPs only on Web App and App Service...'
    Write-output 'Getting Media Service details'
    $MediaService = Get-AzureRmMediaService -ResourceGroupName $resourceGroup
    Write-output 'Starting default media service streaming endpoint'
    Invoke-AzureRmResourceAction -ResourceGroupName $resourceGroup -ResourceType Microsoft.Media/mediaservices/streamingEndpoints -ResourceName $($MediaService.AccountName + '/default') -Action start -Force
    $Endpointstate = Get-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType Microsoft.Media/mediaservices/streamingEndpoints -ResourceName $($MediaService.AccountName + '/default') -ExpandProperties
    While (($Endpointstate.Properties.resourceState -ne 'Running') -or ($Endpointstate.Properties.resourceState -eq 'Starting'))
    {
      Write-Output ('streamingEndpoint status is {0}' -f $Endpointstate.Properties.resourceState)
      $Endpointstate = Get-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType Microsoft.Media/mediaservices/streamingEndpoints -ResourceName $($MediaService.AccountName + '/default') -ExpandProperties
      Write-Output 'will check back the status in 10 seconds..'
      Start-Sleep -Seconds 10
    }
    Write-Output ('Streaming endpoint is {0}' -f $Endpointstate.Properties.resourceState)
    # GET CDN endpoints
    Write-output 'Validating CDN endpoints'
    $CDNEndpoint = Get-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType Microsoft.Cdn/profiles/endpoints
    $CDNEndpointproperties = Get-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType Microsoft.Cdn/profiles/endpoints -ResourceName $CDNEndpoint.Name -ExpandProperties
    $CDNEndpointproperties.properties.isHttpAllowed = $false
    Write-Output 'Updating CDNEndpoint orgin settings (isHttpAllowed to false)'
    $CDNEndpointproperties | Set-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType Microsoft.Cdn/profiles/endpoints -ResourceName $CDNEndpoint.Name -Force

    Write-Host "`nScript execution completed successfully!!!" -ForegroundColor Green        
  }
  #Based on the deployment status, If succeeded and if deployment is update, proceed with SQL post deployment
  Elseif (($Deployment.ProvisioningState -eq 'Succeeded') -and ($task -eq "Update")) 
  {
    Write-Host "`nDeployment is successfully completed, proceeding with the post-deployment steps." -ForegroundColor Green
    Try{ update-webdeploy -resourceGroup $resourceGroup -parametersfile $parametersfile -UserAccount $UserAccount -task $task }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
    Write-Host "`nDeployment is successfully completed, proceeding with the Azure database publishing steps." -ForegroundColor Green
    Try{ sqldbpublish -resourceGroup $resourceGroup -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -parametersfile $parametersfile -UserAccount $UserAccount -externalpublicIP $externalpublicIP }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
    Write-Host "`nScript execution completed successfully!!!" -ForegroundColor Green 
  }
  Else 
  {#Capture the Deployment status and catch the exception if any
    $Deployment; Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) 
  }
}
#Function to update certificate on web app settings in staging slot for fresh installation only. Also update parameter file with the key vault Certificate details.
function update-webdeploy {
  [cmdletbinding()]
  Param(
    [parameter(Mandatory=$true,ValueFromPipeline)]
    [string]$resourceGroup,
    [Parameter(Mandatory=$true)][string]$parametersfile,
    [Parameter(Mandatory=$true)][String]$task,
    [Parameter(Mandatory=$true)][string]$UserAccount
  )    
  Write-Host "`nWebsite post-deployment started" -ForegroundColor Green
  Try { $getParameters = get-Parameters -parametersfile $parametersfile}
  Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
  $webSiteName = ($getparameters).parameters.webSiteName.value
  $storageAccountName = ($getparameters).parameters.DefaultStorageAccountName.value
  $keyVaultName = ($getparameters).parameters.keyVaultName.value
  $storageAccount    = (Get-AzureRmStorageAccount -ResourceGroupName $resourceGroup -Name $storageAccountName)
  $storageAccountContext = ($storageAccount).Context
  $componentName = "AppInsights"+ $webSiteName
  Write-Host "`nAdding access policies to key vault..."
  #Setting Keyvault policies
  Try {$kv = Get-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $resourceGroup}
  Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
  Try {Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -UserPrincipalName $UserAccount -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get,list }
  Catch {Read-host 'Please add Access policies to your account on Key vault - Secrets (get,list,set),certificates (create,get) and press Enterkey.. '}
  $applicationSettingsList = (Get-AzureRmWebAppSlot -ResourceGroupName $resourceGroup -Name $webSiteName -Slot staging).SiteConfig.AppSettings
  #create HashTable
  [hashtable]$appSettingsHashTable = @{}
  [hashtable]$prodappSettingsHashTable = @{}
  $applicationSettingsList | ForEach-Object { $appSettingsHashTable.Add($_.Name, $_.Value) }
  switch($task)
  {
    Fresh 
    {
      $certName = $webSiteName
      Write-Host "`nCreating Key Vault certificate . . . "
      #Create certificate
      $selfSignedCertPolicy = New-AzureKeyVaultCertificatePolicy -SubjectName ("CN={0}" -f $certName) -IssuerName "Self" -ValidityInMonths 12
      Add-AzureKeyVaultCertificate -Name $certName -VaultName $keyVaultName -CertificatePolicy $selfSignedCertPolicy
      $keyVaultCert = Get-AzureKeyVaultCertificate -VaultName $keyVaultName -Name $certName
      while (($keyVaultCert.Thumbprint -eq "") -or ($null -eq $keyVaultCert.Thumbprint)) {
        Write-Host "`nCertificate creation in progress"
        Write-Host "Waiting 10 seconds to check certificate creation status . . . "
        Start-Sleep -Seconds 10
        $keyVaultCert = Get-AzureKeyVaultCertificate -VaultName $keyVaultName -Name $certName
      }
      Write-Host "`nEnabling diagnostic logs..."
      #create container in storage account
      $logsContainerName = "diagnosticlogs"
      New-AzureStorageContainer -Name $logsContainerName -Context $storageAccountContext
      #Create container SAS url
      $containerUrl = (Get-AzureStorageContainer -Context $storageAccountContext -Name $logsContainerName).CloudBlobContainer.Uri.AbsoluteUri
      $containerSASToken = New-AzureStorageContainerSASToken -Name $logsContainerName -Permission rwdl -StartTime (Get-Date) -ExpiryTime (Get-Date).AddYears(10) -Context $storageAccountContext
      $diagnosticLogsUrl = $containerUrl + $containerSASToken
      #Replace this value in Key Vault
      $diagnosticLogsUrlSecure = ConvertTo-SecureString $diagnosticLogsUrl -AsPlainText -Force
      Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LogsSASUrl' -SecretValue $diagnosticLogsUrlSecure
      Write-Host "`nUpdating WebApp's settings . . . "
      #update HashTable and correspondingly, webapp
      $appSettingsHashTable["MediaServicesADCertificateSecretURI"] = $keyVaultCert.SecretId
      $appSettingsHashTable["TokenCertificateEndpointInKeyVault"] = $keyVaultCert.Id
      $appSettingsHashTable["TokenKeysEndpointInKeyVault"] = $keyVaultCert.KeyId
      $appSettingsHashTable["WEBSITE_LOAD_CERTIFICATES"] = $keyVaultCert.Thumbprint
      $appSettingsHashTable["DIAGNOSTICS_AZUREBLOBCONTAINERSASURL"] = $diagnosticLogsUrl
      $prodappSettingsHashTable["DIAGNOSTICS_AZUREBLOBCONTAINERSASURL"] = $diagnosticLogsUrl
      $prodappSettingsHashTable["DIAGNOSTICS_AZUREBLOBRETENTIONINDAYS"] = "28"
      $appSettingsHashTable["Features:PullAppInsightsData"] = "true"
      $appSettingsHashTable["PublisherAuthorizationToken"] = [guid]::NewGuid()
      $appSettingsHashTable["CertificateName"] = $keyVaultCert.Name
      #Setting up the keyVault Certificate details and Createupdateproduction values to parameters file.
      ($getparameters).parameters.AppSetting_KeyVaultCertificateUrl_Value.value = $keyVaultCert.Id
      ($getparameters).parameters.AppSetting_KeyVaultSecretUrl_Value.value =$keyVaultCert.SecretId
      ($getparameters).parameters.AppSetting_KeyVaultKeysUrl_Value.value = $keyVaultCert.KeyId
      ($getparameters).parameters.AppSetting_KeyVaultCertThumbprint_Value.value = $keyVaultCert.Thumbprint
      ($getparameters).parameters.createUpdateProduction.value = "false"
      $getparameters | convertto-json -Depth 100 | Set-Content $parametersfile -Force
      Set-AzureRmWebAppSlot -ResourceGroupName $resourceGroup -Name $webSiteName -Slot staging -AppSettings $appSettingsHashTable | Out-Null
      Set-AzureRmWebAppSlot -ResourceGroupName $resourceGroup -Name $webSiteName -Slot production -AppSettings $prodappSettingsHashTable | Out-Null
      Restart-AzureRmWebAppSlot -ResourceGroupName $ResourceGroup -Name $webSiteName -Slot production
    }
    Update
    {
      $keyVaultCert = Get-AzureKeyVaultCertificate -VaultName $keyVaultName
      $diagnosticLogsUrl = ($applicationSettingsList | Where-Object {$_.Name -eq 'DIAGNOSTICS_AZUREBLOBCONTAINERSASURL'} | Select-Object -ExpandProperty Value).Value
      #Check if new settings exists
      if('Features:PullAppInsightsData' -notcontains $applicationSettingsList.Name) { $appSettingsHashTable["Features:PullAppInsightsData"]= 'true' }
      if('PublisherAuthorizationToken' -notcontains $applicationSettingsList.Name) { $appSettingsHashTable["PublisherAuthorizationToken"]= [guid]::NewGuid() }
      if('CertificateName' -notcontains $applicationSettingsList.Name) { $appSettingsHashTable["CertificateName"]=$keyVaultCert.Name }
      Set-AzureRmWebAppSlot -ResourceGroupName $resourceGroup -Name $webSiteName -Slot staging -AppSettings $appSettingsHashTable | Out-Null    
    }
  }
  #Enabling ApplicationInsightsContinuousExport
  if(!(Get-AzureRmApplicationInsightsContinuousExport -ResourceGroupName $resourceGroup -Name $componentName))
  {
    Write-Host "`nEnabling ApplicationInsightsContinuousExport..."
    $storageSAS = New-AzureStorageContainerSASToken -Name $logsContainerName -Permission w -StartTime (Get-Date) -ExpiryTime (Get-Date).AddYears(10) -Context $storageAccountContext
    $storageSASUri = $containerUrl + $storageSAS
    New-AzureRmApplicationInsightsContinuousExport -ResourceGroupName $resourceGroup -Name $componentName -DocumentType "Custom Event" -StorageAccountId $storageAccount.Id -StorageLocation $storageAccount.Location -StorageSASUri $storageSASUri -Verbose
  }
  #Applying the Storgae CORS rule on newly deployed Web App. #CORS Policy for Azure Blob Storage
  Write-Host 'Updating storage CORS rule...'
  $CorsRule = ( @{AllowedHeaders=@("*"); ExposedHeaders=@("x-ms-meta-data*"); AllowedOrigins=@("https://"+$webSiteName+".azurewebsites.net"); MaxAgeInSeconds=200; AllowedMethods=@("Get")} )
  Set-AzureStorageCORSRule -ServiceType Blob -Context $storageAccountContext -CorsRules $CorsRule
  Write-Host 'Restarting Webapp in staging slot...'
  Restart-AzureRmWebAppSlot -ResourceGroupName $ResourceGroup -Name $webSiteName -Slot staging
  Write-Host "Website post-deployment completed successfully.`n" -ForegroundColor Green
}
#Function to publish the DB
function sqldbpublish {
  [cmdletbinding()]
  Param(
    [parameter(ValueFromPipeline)]
    [string]$resourceGroup,
    [string]$sqlPackagePath,
    [string]$adminEmailAddress,
    [string]$dacpacPackagePath,
    [string]$parametersfile,
    [String]$UserAccount,
    [String]$externalpublicIP
  )
  Write-Host "Azure database publishing started" -ForegroundColor Green    
  Try { $getParameters = get-Parameters -parametersfile $parametersfile}
  Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
  $databaseNames = @()
  $databaseNames += ($getparameters).parameters.stagingDatabaseName.value
  $databaseNames += ($getparameters).parameters.databaseName.value
  $sqlServerAccountName = ($getparameters).parameters.sqlserverName.value
  $sqlServerExpandedName = "{0}.database.windows.net" -f $sqlServerAccountName
  $keyVaultName = ($getparameters).parameters.keyVaultName.value
  Try { Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -UserPrincipalName $UserAccount -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get }
  Catch {Read-host 'Please add Access policies to your account on Key vault - Secrets (get,list,set),certificates (create,get) and press Enterkey.. '}
  Start-sleep 5
  function get-ip  {   param(  
      [Parameter(Mandatory=$true)]  
      [ValidateScript({$_ -match [IPAddress]$_ })]  
    [String]$ip)      
    $ip
  }
  $clientIp = get-ip -ip $externalpublicIP
  if($clientIp)
  {
    $rule_name = "ClientIP_"+ (Get-Date -Format FileDateTimeUniversal)
    Write-Host "Adding SQL Server Firewall setting for Client IP: $clientIp" -ForegroundColor Green
    Try { New-AzureRmSqlServerFirewallRule -server $sqlServerAccountName -resourcegroup $resourcegroup -FirewallRuleName $rule_name -StartIpAddress $clientIp -EndIpAddress $clientIp }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
    Write-Host "SQL Server Firewall setting done" -ForegroundColor Green    
  }
  else
  {
    Read-Host "`nAdd firewall setting for SQL server in the Azure portal and press enter (More details here: https://docs.microsoft.com/en-us/azure/sql-database/sql-database-firewall-configure)"
  }
  $administratorLogin = (Get-AzureKeyVaultSecret -VaultName $keyVaultName -Name administratorLogin).SecretValueText
  $administratorLoginPassword = (Get-AzureKeyVaultSecret -VaultName $keyVaultName -Name administratorLoginPassword).SecretValueText
  $databasePassword = (Get-AzureKeyVaultSecret -VaultName $keyVaultName -Name databasePassword).SecretValueText
  foreach ($databaseName in $databaseNames )
  {
    Write-Host ("`nDeploying database {0}. . .`n " -f $databaseName)
    & $sqlPackagePath /Action:Publish `
    /SourceFile:$dacpacPackagePath `
    /TargetServerName:$sqlServerExpandedName `
    /TargetUser:$administratorLogin `
    /TargetPassword:$administratorLoginPassword `
    /TargetDatabaseName:$databaseName `
    /Variables:MlxSqlServicePassword=$databasePassword `
    /Variables:AdminEmailAddress=$adminEmailAddress `
    /p:BlockOnPossibleDataLoss=false
  }
  Write-Host "Publishing database completed successfully`n" -ForegroundColor Green
}
function Enable-http2https
{
  #Updating the Web Site Postdeployment steps (Enable HTTP2 and HTTPS only)
  param([Parameter(Mandatory=$true)][string]$resourceGroup)
  $ResourceTypes = @('Microsoft.Web/sites', 'Microsoft.Web/sites/slots')
  $WebAppPropertiesObject = @{ 'siteConfig' = @{ 'Http20Enabled' = $true } }
  
  foreach ($ResourceType in $ResourceTypes)
  {
    $apphttpversion = $apphttponly = @()
    #Enabling HTTP 2.0 version
    $apphttpversion = Get-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType $ResourceType
    $apphttpversion | Set-AzureRmResource -PropertyObject $WebAppPropertiesObject -Force
    $apphttponly = Get-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType $ResourceType -ExpandProperties
    #Enabling HTTP only
    $apphttponly.Properties.httpsOnly = $true
    $apphttponly | Set-AzureRmResource -ResourceGroupName $resourceGroup -ResourceType $ResourceType -Force
  } 
}
#Actual Script starts here.
get-powershellmodule -version $AzRMversion
$task = get-deploymenttype
$UserAccountResourcegroup = Try { AzureUserContext } Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
$UserAccount = $($UserAccountResourcegroup.User)
$ResourceGroup = $($UserAccountResourcegroup.ResourceGroup)
$ResourceGroupLocation = $($UserAccountResourcegroup.Location)
If(!$ResourceGroup)
{
  Write-Host "Please select a valid Resource Group and run the script once again." -ForegroundColor Red; Break;
}
Write-host "Selected ResourceGroup name is $ResourceGroup" -ForegroundColor Green
$adminEmailAddress = Read-Host "Enter ORG admin email address / Phone Number "
$externalpublicIP = Invoke-RestMethod http://ipinfo.io/json | Select-Object -exp ip
switch ($task.tolower()) 
{
  update
  {
    #Get the parameters from existing parameters file and check the value of the createUpdateProduction parameter value.
    Try { $getParameters = get-Parameters -parametersfile $parametersfile }
    Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
    $createUpdateProduction = ($getParameters).parameters.createUpdateProduction.value
    #Validate the createUpdateProduction parameter for update deployment 
    if($createUpdateProduction -eq "true")
    { 
      Write-Host 'Please set the parameter createUpdateProduction as "false" in parameters file to continue with the update deployment..' -ForegroundColor Red; 
      Break;
    }
    else 
    {
      Write-Host "Starting the deployment .." -ForegroundColor Green
      $Deployment = deploy -resourceGroup $ResourceGroup -DeploymentName $DeploymentName -template $template -parametersfile $parametersfile `
      -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -task $task -UserAccount $UserAccount -externalpublicIP $externalpublicIP
    }
  }
  fresh
  {
    $Environment = get-identitytype
    #Read the website name  and test the website for valid name
    $websitename = validatewebsitename
    #Capture inputs from User and create parameter file.
    Try { inputparameters -ResourceGroup $ResourceGroup -webSiteName $webSiteName -parametersfile $parametersfile -ResourceGroupLocation $ResourceGroupLocation -Environment $Environment -UserAccount $UserAccount}
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }            
    #If parameter file exists, proceed with the deployment.
    If(Test-Path $parametersfile)
    {
		Write-Host "Starting the deployment .." -ForegroundColor Green
		$Deployment = deploy -resourceGroup $ResourceGroup -DeploymentName $DeploymentName -template $template -parametersfile $parametersfile `
				-sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -task $task -UserAccount $UserAccount -externalpublicIP $externalpublicIP
    }
    else
    {
		Write-host "Parameters file creation failed at the path: $parametersfile. Please re-run the script." -ForegroundColor Red;
        Break;
    }
  }
}
$EndTime = Get-Date
$TimeSpan = New-TimeSpan -End $EndTime -Start $StartTime
Write-Host "`nTime Taken for script execution : $TimeSpan" -ForegroundColor Green