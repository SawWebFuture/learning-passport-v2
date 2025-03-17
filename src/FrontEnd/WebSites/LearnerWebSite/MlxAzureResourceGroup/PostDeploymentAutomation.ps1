#region Initialization
Connect-AzureRmAccount

$subscriptionId = ""
$resourceGroupName = ""
$adminEmailAddress = ""
$sqlPackagePath = ".\sqlpackage.exe"
$dacpacPackagePath = ".\MlxDatabase.dacpac"
#endregion

Select-AzureRmSubscription -Subscription $subscriptionId

#region Getting resource names from the resource group

Write-Host "Getting resource names from the resource group..."

#Get website name
$webAppName = (Get-AzureRmResource -ResourceGroupName $resourceGroupName | where {$_.ResourceType -eq "Microsoft.Web/sites" } | Select-Object -First 1).Name
Write-Host ("`nWeb app name taken as {0} from the resource group" -f $webAppName)

#Get key vault name
$keyVaultName = (Get-AzureRmResource -ResourceGroupName $resourceGroupName | where {$_.ResourceType -eq "Microsoft.KeyVault/vaults" } | Select-Object -First 1).Name
Write-Host ("`nKey Vault name taken as {0} from the resource group" -f $keyVaultName)

#Get storage account name
$storageAccountName = (Get-AzureRmResource -ResourceGroupName $resourceGroupName | where {$_.ResourceType -eq "Microsoft.Storage/storageAccounts" } | Select-Object -First 1).Name
Write-Host ("`nStorage account name taken as {0} from the resource group" -f $storageAccountName)

#Create SQL server name
$sqlServerAccountName = (Get-AzureRmResource -ResourceGroupName $resourceGroupName | where {$_.ResourceType -eq "Microsoft.Sql/servers"}).Name
Write-Host ("`nSQL server account name taken as {0} from the resource group" -f $sqlServerAccountName)
$sqlServerExpandedName = "{0}.database.windows.net" -f $sqlServerAccountName
#endregion

#region Save previously existing App Settings
$applicationSettingsListPre = (Get-AzureRmWebAppSlot -ResourceGroupName $resourceGroupName -Name $webAppName -Slot staging).SiteConfig.AppSettings
#create HashTable
$appSettingsHashTablePre = @{}
$applicationSettingsListPre | ForEach-Object { $appSettingsHashTablePre.Add($_.Name, $_.Value) } 
#endregion

#region Create Key Vault certificate and store certificate urls
Write-Host "`nAdding access policies to key vault..."

#Add Key vault permissions for the user
Set-AzureRmKeyVaultAccessPolicy -VaultName $keyVaultName -ResourceGroupName $resourceGroupName `
    -UserPrincipalName (Get-AzureRmContext).Account.Id `
    -PermissionsToSecrets get,list,set -PermissionsToCertificates create,get,list

$certName = $webAppName

Write-Host "`nCreating Key Vault certificate . . . "

#Create certificate
$selfSignedCertPolicy = New-AzureKeyVaultCertificatePolicy -SubjectName ("CN={0}" -f $certName) -IssuerName "Self" -ValidityInMonths 12
Add-AzureKeyVaultCertificate -Name $certName -VaultName $keyVaultName -CertificatePolicy $selfSignedCertPolicy
$keyVaultCert = Get-AzureKeyVaultCertificate -VaultName $keyVaultName -Name $certName

while(($keyVaultCert.Thumbprint -eq $null) -or ($keyVaultCert.Thumbprint -eq "")){
    Write-Host "`nCertificate creation in progress"
    Write-Host "Waiting 10 seconds to check certificate creation status . . . "
    Start-Sleep -Seconds 10
    $keyVaultCert = Get-AzureKeyVaultCertificate -VaultName $keyVaultName -Name $certName
}

#endregion

#region Enable diagnostic logs

Write-Host "`nEnabling diagnostic logs..."

#create container in storage account
$storageAccountContext = (Get-AzureRmStorageAccount -ResourceGroupName $resourceGroupName -Name $storageAccountName).Context
$logsContainerName = "diagnosticlogs"
New-AzureStorageContainer -Name $logsContainerName -Context $storageAccountContext

#Create container SAS url
$containerUrl = (Get-AzureStorageContainer -Context $storageAccountContext -Name $logsContainerName).CloudBlobContainer.Uri.AbsoluteUri
$containerSASToken = New-AzureStorageContainerSASToken -Name $logsContainerName -Permission rwdl -StartTime (Get-Date) -ExpiryTime (Get-Date).AddYears(10) -Context $storageAccountContext
$diagnosticLogsUrl = $containerUrl + $containerSASToken

Write-Host ("`nDiagnostic logs url => {0}`n" -f $diagnosticLogsUrl)

#Replace this value in Key Vault
$diagnosticLogsUrlSecure = ConvertTo-SecureString $diagnosticLogsUrl -AsPlainText -Force
Set-AzureKeyVaultSecret -VaultName $keyVaultName -Name 'LogsSASUrl' -SecretValue $diagnosticLogsUrlSecure

#endregion

#region Update Application Settings

Write-Host "`nUpdating WebApp's settings . . . "

$applicationSettingsList = (Get-AzureRmWebAppSlot -ResourceGroupName $resourceGroupName -Name $webAppName -Slot staging).SiteConfig.AppSettings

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

Set-AzureRmWebAppSlot -ResourceGroupName $resourceGroupName -Name $webAppName -Slot staging -AppSettings $appSettingsHashTable | Out-Null
#endregion

#region database

# [ToDo] Add firewall setting to SQL server using powershell, currently manual
Read-Host "`nAdd firewall setting in the portal and press enter (More details here: https://docs.microsoft.com/en-us/azure/sql-database/sql-database-firewall-configure)"

$databaseNames = (Get-AzureRmResource -ResourceGroupName $resourceGroupName | where {$_.ResourceType -eq "Microsoft.Sql/servers/databases"}).Name
$administratorLogin = (Get-AzureKeyVaultSecret -VaultName $keyVaultName -Name administratorLogin).SecretValueText
$administratorLoginPassword = (Get-AzureKeyVaultSecret -VaultName $keyVaultName -Name administratorLoginPassword).SecretValueText
$databasePassword = (Get-AzureKeyVaultSecret -VaultName $keyVaultName -Name databasePassword).SecretValueText

$databaseNames | ForEach-Object {
  $databaseName = ($_.split("/"))[1]

  if($databasename -ne "master")
  {
    Write-Host ("`nDeploying database {0}. . . " -f $databaseName)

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
}


#endregion

Write-Host "`nRestarting the web app in the staging slot...`n"
Restart-AzureRmWebAppSlot -ResourceGroupName $resourceGroupName -Name $webAppName -Slot staging

Write-Host "`nREPLACE THESE VALUES IN THE parameters.json file =>`n"
Write-Host ("AppSetting_KeyVaultCertificateUrl_Value: {0}" -f $keyVaultCert.Id)
Write-Host ("AppSetting_KeyVaultSecretUrl_Value: {0}" -f $keyVaultCert.SecretId)
Write-Host ("AppSetting_KeyVaultKeysUrl_Value: {0}" -f $keyVaultCert.KeyId)
Write-Host ("AppSetting_KeyVaultCertThumbprint_Value: {0}" -f $keyVaultCert.Thumbprint)

Write-Host "`n DONE !!!"