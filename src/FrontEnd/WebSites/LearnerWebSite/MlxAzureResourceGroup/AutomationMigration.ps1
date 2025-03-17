Clear-Host
$root = $psscriptroot
# Login to AzureRM Account
Login-AzureRmAccount
$StartTime = Get-Date
$SubscriptionId = Read-Host "Enter Azure Subscription Id "
$templateFile = Join-Path $root -childpath "migrationTemplate.json"
$parametersFile = Join-Path $root -childpath "parameters.json"
$webSiteAdmin = Read-Host "Enter admin email address / Phone Number "
$DeploymentName = "AutomationMigration"
$AzRMversion = "6.13.1"

# Function to catch Exception and break
Function Get-Exception
{
    [cmdletbinding()]
    Param([parameter(ValueFromPipeline)]
            [string]$Exception)

    Write-Error "Caught an exception!"
    Write-Error "Exception Type: $($Exception.GetType().FullName)"
    Write-Error "Exception Message: $Exception.Message"
    Exit 1;
}

# Function to validate the Powershell AzureRM module version. If module does not exist, install new module with provided version
Function Get-PowershellModule
{
    [cmdletbinding()]
    Param([parameter(ValueFromPipeline)]
            [string]$version)
    
    # Check if the AzureRM is already installed on the machine.
    Try 
    { 
        $module = Get-InstalledModule -Name AzureRM -AllVersions -ErrorAction SilentlyContinue
        # If azureRM module is not installed, Install required version of module and load it.
        If(!$module)
        {
            Write-Host "AzureRM Powershell module does not exist. Installing module now." -ForegroundColor Yellow
            Install-Module -Name AzureRM -RequiredVersion $version -Force -Scope CurrentUser
            Import-Module  AzureRM | Out-Null
        }
        elseIf ($module.version -lt $version) 
        { 
            Write-Host "Updating AzureRM Powershell module." -ForegroundColor Green 
            Get-Module -Name AzureRM | Update-Module -RequiredVersion $version -Force  | out-null}
            # Load module, if not loaded.
            If (!(Get-module AzureRM)) {  Import-Module -Name AzureRM -Force | Out-Null 
        }
    }
    Catch { Get-Exception -Exception $($_.Exception) }
}

Get-PowershellModule -version $AzRMversion

# Connecting to Azure subscription and setting current context.
Get-AzureRmSubscription -SubscriptionId $SubscriptionId | Out-Null
Set-AzureRmContext -SubscriptionId $SubscriptionId | Out-Null

# Capture resourcegroup list from the subscription.
Try { $ResourceGroupList = Get-AzureRmResourceGroup | Select-Object ResourceGroupName, Location }
Catch { Get-Exception -Exception $($_.Exception) }

# Select the required resourcegroup from the list.
$SelectedResourceGroup = ($ResourceGroupList | Select-Object ResourceGroupName,Location | Out-GridView -OutputMode Single  -Title "Please select Resource Group Name")
$ResourceGroup = $SelectedResourceGroup.ResourceGroupName

If(!$ResourceGroup)
{
    Throw "Please select a valid Resource Group and run the script once again."
}

Write-Host "Selected ResourceGroup name: $ResourceGroup" -ForegroundColor Yellow

Try { New-AzureRmRoleAssignment -SignInName (Get-AzureRmADUser).UserPrincipalName -RoleDefinitionName "User Access Administrator" -ResourceGroupName $ResourceGroup -ErrorAction SilentlyContinue}
Catch { Get-Exception -Exception $($_.Exception) }

Write-Host "Getting existing resource locations..." -ForegroundColor Green

# Reading parameters file
$parametersJson = Get-Content -Raw -Path $parametersFile | ConvertFrom-Json

# Getting website resource
$webSiteName = $parametersJson.Parameters.webSiteName.Value
$webappRef = Get-AzureRmWebApp -ResourceGroupName $ResourceGroup -Name $webSiteName
Write-Host "Existing web site name: $webSiteName" -ForegroundColor Yellow

# Getting existing resource locations and names
$appInsightsLocation = (Get-AzureRmApplicationInsights -ResourceGroupName $ResourceGroup -Name ("AppInsights" + $webSiteName)).Location
Write-host "Existing app insights location: $appInsightsLocation" -ForegroundColor Yellow
$parametersJson.parameters | Add-Member -Type NoteProperty -Name 'appInsightsLocation' -Value (New-Object psobject -Property @{value=$appInsightsLocation})

$appServiceLocation = $webappRef.Location
Write-host "Existing app service location: $appServiceLocation" -ForegroundColor Yellow
$parametersJson.parameters | Add-Member -Type NoteProperty -Name 'appServiceLocation' -Value (New-Object psobject -Property @{value=$appServiceLocation})

$mediaServiceLocation = (Get-AzureRmMediaService -ResourceGroupName $ResourceGroup -AccountName $parametersJson.Parameters.mediaServicesAccountName.Value).Location
Write-host "Existing media services location: $mediaServiceLocation" -ForegroundColor Yellow
$parametersJson.parameters | Add-Member -Type NoteProperty -Name 'mediaServiceLocation' -Value (New-Object psobject -Property @{value=$mediaServiceLocation})

$appServicePlanLocation = (Get-AzureRmAppServicePlan -ResourceGroupName $ResourceGroup -Name $parametersJson.Parameters.hostingPlanName.Value).Location
Write-host "Existing app service plan location: $appServicePlanLocation" -ForegroundColor Yellow
$parametersJson.parameters | Add-Member -Type NoteProperty -Name 'appServicePlanLocation' -Value (New-Object psobject -Property @{value=$appServicePlanLocation})

$keyVaultLocation = (Get-AzureRmKeyVault -ResourceGroupName $ResourceGroup -Name $parametersJson.Parameters.keyVaultName.Value).Location
Write-host "Existing key vault location: $keyVaultLocation" -ForegroundColor Yellow
$parametersJson.parameters | Add-Member -Type NoteProperty -Name 'keyVaultLocation' -Value (New-Object psobject -Property @{value=$keyVaultLocation})

$diagnosticsStorageAccountName = $parametersJson.Parameters.DefaultStorageAccountName.Value
$storageLocation = (Get-AzureRmStorageAccount -ResourceGroupName $ResourceGroup -Name $diagnosticsStorageAccountName).Location
Write-host "Existing storage account location: $storageLocation" -ForegroundColor Yellow
$parametersJson.parameters | Add-Member -Type NoteProperty -Name 'storageLocation' -Value (New-Object psobject -Property @{value=$storageLocation})

Write-Host "Deploying automation resources..." -ForegroundColor Green

Try
{
    # Starting the deployment  
    $Deployment = New-AzureRmResourceGroupDeployment -ResourceGroupName $resourceGroup `
                                                     -Name $DeploymentName `
                                                     -TemplateFile $templateFile `
                                                     -webSiteAdmin $webSiteAdmin `
                                                     -diagnosticsStorageAccountName $diagnosticsStorageAccountName `
                                                     -Verbose
}
Catch { Get-Exception -Exception $($_.Exception) }
        
# Capture the Deployment status and catch the exception if any
if ($Deployment.ProvisioningState -ne 'Succeeded')
{
    $Deployment; Get-Exception -Exception $($_.Exception) 
}

Write-Host "Automation resources deployed successfully!" -ForegroundColor Green
Write-Host "Finishing up..." -ForegroundColor Green

# Updating the parameters file        
$automationAccountName = (Get-AzureRmAutomationAccount -ResourceGroupName $ResourceGroup).AutomationAccountName
$parametersJson = ($parametersJson | ConvertTo-Json -Depth 100)
New-AzureRmAutomationVariable -ResourceGroupName $resourceGroup -AutomationAccountName $automationAccountName -Name "parametersJson" -Encrypted $false -Value $parametersJson

# TODO
# Run update runbook

Write-Host "Automation migration completed successfully!" -ForegroundColor Green

$EndTime = Get-Date
$TimeSpan = New-TimeSpan -End $EndTime -Start $StartTime
Write-Host "`nTime Taken for script execution : $TimeSpan" -ForegroundColor Green