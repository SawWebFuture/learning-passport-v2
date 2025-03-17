Clear-Host
$root = $psscriptroot
$SubscriptionId = read-host "Enter Azure SubscriptionId "
$dacpacPackagePath = $root + "\MlxDatabase.dacpac"
$template = Join-Path $root -childpath "\ProvisionResources.json"
$parametersfile = Join-Path $root -childpath "\parameters.json"
$adminEmailAddress = Read-Host "Enter admin email address for database publishing "
$DeploymentName = "sangamdeployment"
$AzRMversion = "6.13.1"
$sqlPackagePath = "C:\Program Files (x86)\Microsoft SQL Server\140\DAC\bin\SqlPackage.exe"
#Login to AzureRM Account
Login-AzureRmAccount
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
#get-powershellmodule function to validate the Powershell AzureRM module version. If module does not exist, install module with specific version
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
                Write-Host "AzureRM Powershell module does not exist. Installing module now." -ForegroundColor Yellow
                Install-Module -Name AzureRM -RequiredVersion $version -Force -Scope CurrentUser
                Import-Module  AzureRM | Out-Null
                }

            elseIf ($module.version -lt $version) 
                { Write-Host "Updating AzureRM Powershell module." -ForegroundColor Green 
                    Get-Module -Name AzureRM | Update-Module -RequiredVersion $version -Force  | out-null}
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
        Write-Host "You have selected New deployment" -ForegroundColor Green
    }
else
    {
        $task = "Update"
        Write-Host "You have selected Update deployment" -ForegroundColor Green
    }
    return $task
}
#Get the parameters from the Parameters json file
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
[cmdletbinding()]
    Param(
        [parameter(ValueFromPipeline)]
        [string]$parametersfile        
    )    
    $EnvMessage = "Select the identity type."
    #$Aadhaar = new-Object System.Management.Automation.Host.ChoiceDescription "&Aadhaar", "help"
    $Phone = new-Object System.Management.Automation.Host.ChoiceDescription "&Phone", "help"
    #$LinkedIn = new-Object System.Management.Automation.Host.ChoiceDescription "&LinkedIn", "help"
    $AzureADB2C = new-Object System.Management.Automation.Host.ChoiceDescription "&Social identities", "help"
    $AzureAD = new-Object System.Management.Automation.Host.ChoiceDescription "Azure Active &Directory", "help"
    #$Kaizala = new-Object System.Management.Automation.Host.ChoiceDescription "&Kaizala", "help"
    $EnvChoice = [System.Management.Automation.Host.ChoiceDescription[]]($AzureADB2C,$Phone, $AzureAD)
    $EnvAnswer = $host.ui.PromptForChoice($caption, $EnvMessage, $EnvChoice, 1)
    If ($EnvAnswer -eq 0) { $Environment = "AzureADB2C";Write-Host "Selected identity type: Social identities" -ForegroundColor Green }
    elseif ($EnvAnswer -eq 1) { $Environment = "Phone"; Write-Host "Selected identity type: Phone" -ForegroundColor Green}
    elseif ($EnvAnswer -eq 2) { $Environment = "AzureAD"; Write-Host "Selected identity type: Azure Active Directory" -ForegroundColor Green}
    return $Environment
}
#create a new Keyvault for Fresh deployment.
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
    $keyVaultName = $webSiteName.Substring(0,14) +"-kv"
    $kv = Get-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue
    #If Keyvault does not exist, create a new key vault.
    if (!$kv)
        {
        Write-Host "`nCreating New KeyVault : $KeyVaultName" -ForegroundColor Green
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
#Capture inputs from user for fresh deployment and set default variables
function inputparameters{
[cmdletbinding()]
    Param(
        [parameter(ValueFromPipeline)]
        [string] $keyVaultName,
        [string] $webSiteName,
        [string] $parametersfile,
        [string] $ResourceGroupLocation,
        [String] $Environment
    )
    Write-Host "`nCapturing the inputs for deployment.`n" -ForegroundColor Green 
    $AppSetting_AppTitle_Value = Read-Host "Enter the App Title."    
    $NAvalue = "NA" | ConvertTo-SecureString -AsPlainText -Force
    #Setting the default secrets to NA
    $LogsSASUrl = $AadhaarExternalAuthClientSecret =$PhoneExternalAuthClientSecret = $LinkedInExternalAuthClientSecret = $AzureADB2CExternalAuthClientSecret = $AzureADExternalAuthClientSecret = $KaizalaExternalAuthClientSecret = $NAvalue
    $administratorLogin = ConvertTo-SecureString (Read-Host "Enter the SQL Server Administrator Username.") -AsPlainText -Force
    $administratorLoginPassword = ConvertTo-SecureString  (Read-Host "Enter the SQL Server Administrator Password.") -AsPlainText -Force
    $databasePassword = ConvertTo-SecureString  (Read-Host "Enter the Database Password.") -AsPlainText -Force
    $TelemetrySASToken = ConvertTo-SecureString  (Read-Host "Enter the Telemetry token obtained from Sangam team.") -AsPlainText -Force
    $ErrorTracesSASToken = ConvertTo-SecureString  (Read-Host "Enter the Error Traces token obtained from Sangam team.") -AsPlainText -Force
    $PublishDataUniqueGUID = (Read-Host "Enter the Publish Data string obtained from Sangam team.")
    #Based on the identity type, please capture the required authentication parameters.
    switch ($Environment.tolower()) {
            aadhaar {
                $AppSetting_idpSelection_Value = 0
                [string] $AadhaarExternalAuthClientId = (Read-Host "Enter the Client ID")
                $AadhaarExternalAuthClientSecret = ConvertTo-SecureString  (Read-Host "Enter the Client Secret.") -AsPlainText -Force
            }
            azureadb2c {
                $AppSetting_idpSelection_Value = 1
                [string] $AzureADB2CExternalAuthClientId = (Read-Host "Enter the Client ID")
                [SecureString] $AzureADB2CExternalAuthClientSecret = ConvertTo-SecureString  (Read-Host "Enter the Client Secret.") -AsPlainText -Force
                [string] $AzureADB2CExternalAuthTenant = (Read-Host "Enter the Tenant Name")
                [string] $AzureADB2CExternalAuthPolicy = (Read-Host "Enter the Policy Name")
                $AppSetting_ida_AuthTenant_Value = $AzureADB2CExternalAuthTenant
                $AppSetting_ida_AuthClientId_Value = $AzureADB2CExternalAuthClientId
            }
            phone {
                $AppSetting_idpSelection_Value = 2
                [string] $PhoneExternalAuthClientId = (Read-Host "Enter the Client ID")
                $PhoneExternalAuthClientSecret = ConvertTo-SecureString  (Read-Host "Enter the Client Secret.") -AsPlainText -Force
            }
            linkedin {
                $AppSetting_idpSelection_Value = 3
                [string] $LinkedInExternalAuthClientId = (Read-Host "Enter the Client ID")
                $LinkedInExternalAuthClientSecret = ConvertTo-SecureString  (Read-Host "Enter the Client Secret.") -AsPlainText -Force
            }
            azuread {
                $AppSetting_idpSelection_Value = 4
                [string] $AzureADExternalAuthClientId = (Read-Host "Enter the Client ID")
                $AzureADExternalAuthClientSecret = ConvertTo-SecureString  (Read-Host "Enter the Client Secret" ) -AsPlainText -Force
                [string] $AzureADExternalAuthTenant = (Read-Host "Enter the Tenant Name")
                [string] $AzureADExternalAuthTenantId = (Read-Host "Enter the Tenant ID")
                [string] $AzureADExternalAuthResourceId = (Read-Host "Enter the Resource ID")
                [string] $AppSetting_ida_AuthClientId_Value = $AzureADExternalAuthClientId
                $AppSetting_ida_AuthTenant_Value = $AzureADExternalAuthTenant
            }
            kaizala {
                $AppSetting_idpSelection_Value = 5
                [string] $KaizalaExternalAuthClientId = (Read-Host "Enter the Client ID")
                $KaizalaExternalAuthClientSecret = ConvertTo-SecureString  (Read-Host "Enter the Client Secret.") -AsPlainText -Force
            }
        }
    #Setting the Azure Keyvault secrets to Keyvault
    Try {
        Write-Host "Updating the Key vault secrets..." -ForegroundColor Green
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'administratorLogin' -SecretValue $administratorLogin 
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'administratorLoginPassword' -SecretValue $administratorLoginPassword
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'databasePassword' -SecretValue $databasePassword
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'TelemetrySASToken' -SecretValue $TelemetrySASToken
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'ErrorTracesSASToken' -SecretValue $ErrorTracesSASToken
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LogsSASUrl' -SecretValue $LogsSASUrl 
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'AadhaarExternalAuthClientSecret' -SecretValue $AadhaarExternalAuthClientSecret
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'PhoneExternalAuthClientSecret' -SecretValue $PhoneExternalAuthClientSecret
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LinkedInExternalAuthClientSecret' -SecretValue $LinkedInExternalAuthClientSecret
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'AzureADB2CExternalAuthClientSecret' -SecretValue $AzureADB2CExternalAuthClientSecret
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'AzureADExternalAuthClientSecret' -SecretValue $AzureADExternalAuthClientSecret
        Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'KaizalaExternalAuthClientSecret' -SecretValue $KaizalaExternalAuthClientSecret
        #Setting permissions to newly created key vault.
        Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -UserPrincipalName ((Get-AzureRmADUser).UserPrincipalName) -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get
        }
    Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
    Write-Host "Key vault secrets updated. Creating parameters file..`n" -ForegroundColor Green
        $keyvaultreference = (Get-AzureRmKeyVault -VaultName $keyVaultName -ResourceGroupName $Resourcegroup).ResourceId
        If($AppSetting_idpSelection_Value -eq "1") {$AppSetting_ida_AuthSignInPolicyId_Value= $AzureADB2CExternalAuthPolicy} else {$AppSetting_ida_AuthSignInPolicyId_Value = ""}
        If($webSiteName.Length > 14){$trimwebsitename = $webSiteName.Substring(0,14)} else {$trimwebsitename = $webSiteName}
        #setting deafult variables based on websitename (Parameters in Parametersjson file).
        $hostingPlanName = $trimwebsitename +"-asp" #Appserviceplan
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
        $AppSetting_BannerBgImage_Value = "/content/images/contoso_random_1.png"
        $AppSetting_contentSelection_Value = 0
        $AppSetting_Features_InstitutionTypeNames_Value = "Organization,Organization,Categories,Category,courses,course"
        $AppSetting_Audience_Value = "https://"+$webSiteName+".azurewebsites.net/"
        $Staging_Audience_Value = "https://"+$webSiteName+"-staging.azurewebsites.net/"
        $AppSetting_ida_AuthAadInstance_Value = "https://login.microsoftonline.com/{0}/v2.0/.well-known/openid-configuration?p={1}"
        $AppSetting_KeyVaultCertificateUrl_Value = ""
        $AppSetting_KeyVaultSecretUrl_Value = ""
        $AppSetting_KeyVaultKeysUrl_Value = ""
        $AppSetting_KeyVaultCertThumbprint_Value = ""
        $AppSetting_LanguagesSupported = "en-US;hi-IN;te-IN;ar-BH"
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
                @{"AzureAD" = @{AzureADExternalAuthClientId = $AzureADExternalAuthClientId; AzureADExternalAuthTenant = $AzureADExternalAuthTenant; AzureADExternalAuthTenantId = $AzureADExternalAuthTenantId; AzureADExternalAuthResourceId = $AzureADExternalAuthResourceId; AzureADExternalAuthClientSecretvalue = ""}}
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
MaxSizeBytes = @{value = $MaxSizeBytes;};`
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
        [Parameter(Mandatory=$false)][string]$dacpacPackagePath
        )    
    Try
        {
        #Setting default values for artifactsLocation and artifactsLocationSasToken
        $artifactsLocationSasToken = "NA" | ConvertTo-SecureString -AsPlainText -Force
        $artifactsLocation = "NA"
        $Deployment = New-AzureRmResourceGroupDeployment -ResourceGroupName $ResourceGroup -Name $DeploymentName -TemplateFile $template -TemplateParameterFile $parametersfile -artifactsLocation $artifactsLocation -artifactsLocationSasToken $artifactsLocationSasToken -Verbose 
        }
        Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
        #Based on the deployment status, If succeeded and if deployment is Fresh, proceed with Website and SQL post deployment
        If (($Deployment.ProvisioningState -eq 'Succeeded') -and ($task -eq "Fresh"))
            {
            Write-Host "`nDeployment is successfully completed, proceeding with the post-deployment steps." -ForegroundColor Green
            Try{ update-webdeploy -resourceGroup $resourceGroup -parametersfile $parametersfile }
            Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
            Try{ sqldbpublish -resourceGroup $resourceGroup -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -parametersfile $parametersfile }
            Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
            Write-Host "`nRestarting the web app in the staging slot...`n"
            Try { Restart-AzureRmWebAppSlot -ResourceGroupName $ResourceGroup -Name $webSiteName -Slot staging }
            Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
            Write-Host "`nSwapping the webapp staging slot with production...`n"
            Start-Sleep -Seconds 60
            Try { Switch-AzureRmWebAppSlot -ResourceGroupName $ResourceGroup -Name $webSiteName -SourceSlotName "Staging" -DestinationSlotName "Production" }
            Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) } 
            Start-Sleep -Seconds 60
            Write-Host "`nScript execution completed successfully!!!" -ForegroundColor Green        
            }
            #Based on the deployment status, If succeeded and if deployment is update, proceed with SQL post deployment
        Elseif (($Deployment.ProvisioningState -eq 'Succeeded') -and ($task -eq "Update")) 
            {
            Write-Host "`nDeployment is successfully completed, proceeding with the Azure database publishing steps." -ForegroundColor Green
            Try{ sqldbpublish -resourceGroup $resourceGroup -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -parametersfile $parametersfile }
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
        [parameter(ValueFromPipeline)]
        [string]$resourceGroup,
        [string]$parametersfile
    )    
    Write-Host "`nWebsite post-deployment started" -ForegroundColor Green
    Try { $getParameters = get-Parameters -parametersfile $parametersfile}
    Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
    $webSiteName = ($getparameters).parameters.webSiteName.value
    $storageAccountName = ($getparameters).parameters.DefaultStorageAccountName.value
    $keyVaultName = ($getparameters).parameters.keyVaultName.value
    Write-Host "`nAdding access policies to key vault..."
    #Setting Keyvault policies
    Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -UserPrincipalName ((Get-AzureRmADUser).UserPrincipalName) -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get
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
    $storageAccountContext = (Get-AzureRmStorageAccount -ResourceGroupName $resourceGroup -Name $storageAccountName).Context
    $logsContainerName = "diagnosticlogs"
    New-AzureStorageContainer -Name $logsContainerName -Context $storageAccountContext
    #Create container SAS url
    $containerUrl = (Get-AzureStorageContainer -Context $storageAccountContext -Name $logsContainerName).CloudBlobContainer.Uri.AbsoluteUri
    $containerSASToken = New-AzureStorageContainerSASToken -Name $logsContainerName -Permission rwdl -StartTime (Get-Date) -ExpiryTime (Get-Date).AddYears(10) -Context $storageAccountContext
    $diagnosticLogsUrl = $containerUrl + $containerSASToken
    #Write-Host ("`nDiagnostic logs url => {0}`n" -f $diagnosticLogsUrl)
    #Replace this value in Key Vault
    $diagnosticLogsUrlSecure = ConvertTo-SecureString $diagnosticLogsUrl -AsPlainText -Force
    Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LogsSASUrl' -SecretValue $diagnosticLogsUrlSecure
    #endregion
    #region Update Application Settings
    Write-Host "`nUpdating WebApp's settings . . . "
    $applicationSettingsList = (Get-AzureRmWebAppSlot -ResourceGroupName $resourceGroup -Name $webSiteName -Slot staging).SiteConfig.AppSettings
    #create HashTable
    $appSettingsHashTable = @{}
    $applicationSettingsList | ForEach-Object { $appSettingsHashTable.Add($_.Name, $_.Value) } 
    #update HashTable and correspondingly, webapp
    $appSettingsHashTable["MediaServicesADCertificateSecretURI"] = $keyVaultCert.SecretId
    $appSettingsHashTable["TokenCertificateEndpointInKeyVault"] = $keyVaultCert.Id
    $appSettingsHashTable["TokenKeysEndpointInKeyVault"] = $keyVaultCert.KeyId
    #$appSettingsHashTable["ADCertificateThumbprint"] = $keyVaultCert.Thumbprint
    $appSettingsHashTable["WEBSITE_LOAD_CERTIFICATES"] = $keyVaultCert.Thumbprint
    $appSettingsHashTable["DIAGNOSTICS_AZUREBLOBCONTAINERSASURL"] = $diagnosticLogsUrl
    #Setting up the keyVault Certificate details and Createupdateproduction values to parameters file.
    ($getparameters).parameters.AppSetting_KeyVaultCertificateUrl_Value.value = $keyVaultCert.Id
    ($getparameters).parameters.AppSetting_KeyVaultSecretUrl_Value.value =$keyVaultCert.SecretId
    ($getparameters).parameters.AppSetting_KeyVaultKeysUrl_Value.value = $keyVaultCert.KeyId
    ($getparameters).parameters.AppSetting_KeyVaultCertThumbprint_Value.value = $keyVaultCert.Thumbprint
    ($getparameters).parameters.createUpdateProduction.value = "false"
    $getparameters | convertto-json -Depth 100 | Set-Content $parametersfile -Force
    Set-AzureRmWebAppSlot -ResourceGroupName $resourceGroup -Name $webSiteName -Slot staging -AppSettings $appSettingsHashTable | Out-Null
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
        [string]$parametersfile
        )
    Write-Host "Azure database publishing started" -ForegroundColor Green    
    Try { $getParameters = get-Parameters -parametersfile $parametersfile}
    Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
    $databaseNames = @()
    $databaseNames += ($getparameters).parameters.databaseName.value
    $databaseNames += ($getparameters).parameters.stagingDatabaseName.value
    $sqlServerAccountName = ($getparameters).parameters.sqlserverName.value
    $sqlServerExpandedName = "{0}.database.windows.net" -f $sqlServerAccountName
    $keyVaultName = ($getparameters).parameters.keyVaultName.value

    Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $ResourceGroup -UserPrincipalName ((Get-AzureRmADUser).UserPrincipalName) -PermissionsToSecrets get, list, set -PermissionsToCertificates create, get
    $external_ip = Invoke-RestMethod http://ipinfo.io/json | Select-Object -exp ip
    function get-ip  
    {   param(  
        [Parameter(Mandatory=$true)]  
        [ValidateScript({$_ -match [IPAddress]$_ })]  
        [String]$ip)      
    $ip
    }
    $clientIp = get-ip -ip $external_ip
    if($clientIp)
        {
        $rule_name = "ClientIP_"+ (Get-Date -Format FileDateTimeUniversal)
        Write-Host "Adding SQL Server Firewall setting for Client IP: $external_ip" -ForegroundColor Green
        New-AzureRmSqlServerFirewallRule -server $sqlServerAccountName -resourcegroup $resourcegroup -FirewallRuleName $rule_name -StartIpAddress $external_ip -EndIpAddress $external_ip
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
#Funtion to validate the website name. 1. Should be alphanumeric. 2. Length should be maximum to 14 charecters
get-powershellmodule -version $AzRMversion
$task = get-deploymenttype
#Connecting to Azure subscription and setting current context.
Get-AzureRmSubscription -SubscriptionId $SubscriptionId | Out-Null
Set-AzureRmContext -SubscriptionId $SubscriptionId | Out-Null
#Capture resourcegroup list from the subscription.
Try{$ResourceGroupList = Get-AzureRmResourceGroup | Select-Object ResourceGroupName,Location}
Catch {Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message)}
#Select the required resourcegroup from the list.
$SelcetedResourceGroup = ($ResourceGroupList | Select-Object ResourceGroupName,Location | Out-GridView -OutputMode Single  -Title "Please select Resourcegroup Name")
$ResourceGroup = $SelcetedResourceGroup.ResourceGroupName
If(!$ResourceGroup)
{
Write-Host "Please select a valid Resource Group and run the script once again." -ForegroundColor Red; Break;
}
Write-host "Selected ResourceGroup name is $ResourceGroup" -ForegroundColor Green
$ResourceGroupLocation = $SelcetedResourceGroup.Location
switch ($task.tolower()) 
    {
    update
        {
        Try { New-AzureRmRoleAssignment -SignInName (Get-AzureRmADUser).UserPrincipalName -RoleDefinitionName "User Access Administrator" -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue}
        Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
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
                                    -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -task $task
            }
        }
    fresh
        {
        $Environment = get-identitytype
        Try { New-AzureRmRoleAssignment -SignInName (Get-AzureRmADUser).UserPrincipalName -RoleDefinitionName "User Access Administrator" -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue}
        Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }
        #Read the website name  and test the website for valid name
        $websitename = Read-Host "Please input the WebSite Name" 
        #Create new keyvault for fresh installation.
        $keyVaultName = CreateKeyVault -ResourceGroup $ResourceGroup -ResourceGroupLocation $ResourceGroupLocation -webSiteName $webSiteName
        #Capture inputs from User and create parameter file.
        Try { inputparameters -keyVaultName $KeyVaultName -webSiteName $webSiteName -parametersfile $parametersfile -ResourceGroupLocation $ResourceGroupLocation -Environment $Environment}
        Catch { Get-Exception -Exceptiontype $($_.Exception.GetType().FullName) -exceptionmessage $($_.Exception.Message) }            
        #If parameter file exists, proceed with the deployment.
        If(Test-Path $parametersfile)
            {
                Write-Host "Starting the deployment .." -ForegroundColor Green
                $Deployment = deploy -resourceGroup $ResourceGroup -DeploymentName $DeploymentName -template $template -parametersfile $parametersfile `
                                    -sqlPackagePath $sqlPackagePath -adminEmailAddress $adminEmailAddress -dacpacPackagePath $dacpacPackagePath -task $task
            }
        else
            {
            Write-host "Parameters file creation failed at the path: $parametersfile. Please re-run the script." -ForegroundColor Red;
            Break;
            }
        }
    }