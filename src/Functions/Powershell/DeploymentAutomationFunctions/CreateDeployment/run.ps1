# Input bindings are passed in via param block.
param($Timer)

# Get the current universal time in the default string format
$currentUTCtime = (Get-Date).ToUniversalTime()

# The 'IsPastDue' porperty is 'true' when the current function invocation is later than scheduled.
if ($Timer.IsPastDue) {
    Write-Host "PowerShell timer is running late!"
}

# Write an information log with the current time.
Write-Host "PowerShell timer trigger function ran! TIME: $currentUTCtime"

# This script requires -Version 3.0 -Modules, AzureRM.KeyVault, AzureRM.profile, AzureRM.Resources

#region Functions

Function GetValidateParameter {
    Param(
        [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Variable
    )

    Process { $Variable }
}

Function Get-MSITokenForResource {
    Param(
        [Parameter(Mandatory = $true)][string]$resourceName
    )

    $MSITokenEndpoint = $env:MSI_ENDPOINT + "?resource=" + $resourceName + "&api-version=2017-09-01"
    $MSITokenResponse = Invoke-RestMethod -Method GET -Uri $MSITokenEndpoint -Headers @{"Secret" = "$env:MSI_SECRET" }
    $AccessToken = $MSITokenResponse.access_token
    return $AccessToken;
}

Function Get-PhoneAuthCreds {
    Param(
        [Parameter(Mandatory = $true)][string]$webSiteName
    )

    $PhoneAuthAPIUrl = 'https://phoneverification.azurefd.net/api/v1/Client'
    $Phoneauthapiparams = @{ 
        ClientName         = $webSiteName
        ClientRedirectUris = @(('https://{0}.azurefd.net/signin-phone' -f $webSiteName), ('https://{0}.azurewebsites.net/signin-phone' -f $webSiteName), ('https://{0}-staging.azurewebsites.net/signin-phone' -f $webSiteName)) 
    }
    $PhoneauthapiBody = (ConvertTo-Json $Phoneauthapiparams)
    $PhoneAuthAPIResponse = Invoke-WebRequest $PhoneAuthAPIUrl -Method Post -Body $PhoneauthapiBody -UseBasicParsing -ContentType 'application/json'
    return $PhoneAuthAPIResponse
}

Function Publish-Database {
    Param(
        [Parameter(Mandatory = $true)][string]$keyvaultName,
        [Parameter(Mandatory = $true)][string]$ResourceGroupName,
        [Parameter(Mandatory = $true)][string]$databaseName,
        [Parameter(Mandatory = $true)][string]$sqlserverName,
        [Parameter(Mandatory = $true)][string]$publicIPs,
        [Parameter(Mandatory = $true)][string]$webSiteAdmin,
        [Parameter(Mandatory = $true)][object]$storageQueue
    )

    $DacpacFilePath = $env:dacpacUrl
    $DownloadSQLPackageUrl = $env:sqlPackageUrl
    $dacpacPackagePath = "$env:TEMP\MlxDatabase.dacpac"

    $sqlPackageZipPath = "$env:TEMP\DatabaseDeployment.zip"
    $sqlPackageFolder = "$env:TEMP\SQLPackage"
    $SQLPackagePath = "$env:TEMP\SQLPackage\sqlpackage.exe"

    # Download SQL package file
    Write-Output ('Publish-Database: Downloading SQLPackage {0} ...' -f $DownloadSQLPackageUrl)
    Invoke-WebRequest -Uri $DownloadSQLPackageUrl -OutFile $sqlPackageZipPath -Verbose
    Expand-Archive -Path $sqlPackageZipPath -DestinationPath $sqlPackageFolder -Force

    # Downloading database DACPAC file
    Write-Output ('Publish-Database: Downloading DacpacFile {0} ...' -f $DacpacFilePath)
    Invoke-WebRequest -Uri $DacpacFilePath -OutFile $dacpacPackagePath -Verbose

    Write-Output 'Initiating database deployments ...'
  
    $sql = Get-AzSqlServer -ResourceGroupName $ResourceGroupName -ServerName $sqlserverName
    $sqlServerExpandedName = $sql.FullyQualifiedDomainName
    $TargetUser = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name administratorLogin -AsPlainText
    $TargetPassword = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name administratorLoginPassword -AsPlainText
    $MlxSqlServicePassword = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name databasePassword -AsPlainText

    # Filtering out ip addresses that are not already added
    $existingFirewallRules = (Get-AzSqlServerFirewallRule -ResourceGroupName $ResourceGroupName -ServerName $sqlserverName) | ForEach-Object { $_.StartIpAddress }
    $whitelistIPs = $publicIPs.Split(',') | Where-Object { $existingFirewallRules -notcontains $_ }

    foreach ($ipAddress in $whitelistIPs) {
        $rule_name = 'AFA_' + $ipAddress
        Write-Output ('Publish-Database: Adding SQL Server Firewall exception for Client IP: {0} ...' -f $ipAddress)
        New-AzSqlServerFirewallRule -Server $sqlserverName -resourcegroup $ResourceGroupName -FirewallRuleName $rule_name -StartIpAddress $ipAddress -EndIpAddress $ipAddress        
    }
    Write-Output 'SQL Server Firewall rules added successfully!'
    
    Start-ThreadJob -Name $databaseName -ScriptBlock {
        $ErrorActionPreference = 'Stop'
        . ([ScriptBlock]::Create($Using:AddStorageQueueMessageDef))
        Write-Output ('Publish-Database: Publishing database {0} ...' -f $Using:databaseName)
        & $Using:SQLPackagePath /Action:Publish /SourceFile:$Using:dacpacPackagePath /TargetServerName:$Using:sqlServerExpandedName /TargetUser:$Using:TargetUser /TargetPassword:$Using:TargetPassword /TargetDatabaseName:$Using:databaseName /Variables:MlxSqlServicePassword=$Using:MlxSqlServicePassword /Variables:AdminEmailAddress=$Using:webSiteAdmin /p:BlockOnPossibleDataLoss=false
        Add-StorageQueueMessage -Status 'Success' -storageQueue $Using:storageQueue -entity 'ProductionDatabase'
        Write-Output ('Publish-Database: Published database {0} ...' -f $Using:databaseName)
    }
}

Function Set-Secret {
    Param(
        [Parameter(Mandatory = $true)][string]$keyVaultName,
        [Parameter(Mandatory = $true)][string]$Variable,
        [Parameter(Mandatory = $true)][SecureString]$SecretValue
    )

    Set-AzKeyVaultSecret -VaultName $keyVaultName -Name $Variable -SecretValue $SecretValue
}

Function New-AzureKeyVaultCert {
    Param(
        [Parameter(Mandatory = $true)][string]$keyVaultName,
        [Parameter(Mandatory = $true)][string]$webSiteName
    )
  
    $certName = $webSiteName
    $selfSignedCertPolicy = New-AzKeyVaultCertificatePolicy -SubjectName ('CN={0}' -f $certName) -IssuerName 'Self' -ValidityInMonths 12
    Add-AzKeyVaultCertificate -Name $certName -VaultName $keyVaultName -CertificatePolicy $selfSignedCertPolicy
    $keyVaultCert = Get-AzKeyVaultCertificate -VaultName $keyVaultName -Name $certName
    While (($keyVaultCert.Thumbprint -eq '') -or ($null -eq $keyVaultCert.Thumbprint)) {
        Write-Output 'Certificate creation in progress ...'
        Write-Output 'Waiting 10 seconds before verifying certificate creation status again ...'
        Start-Sleep -Seconds 5
        $keyVaultCert = Get-AzKeyVaultCertificate -VaultName $keyVaultName -Name $certName
    }
    return $keyVaultCert
}

Function StartStreamingEndpoint {
    Param(
        [Parameter(Mandatory = $true)][string]$ResourceGroupName,
        [Parameter(Mandatory = $true)][string]$SubscriptionId,
        [Parameter(Mandatory = $true)][string]$MediaServicesAccountName,
        [Parameter(Mandatory = $true)][object]$storageQueue,
        [Parameter(Mandatory = $true)][object]$cdnProfileName
    )

    $ErrorActionPreference = 'Stop'
    . ([ScriptBlock]::Create($Using:AddStorageQueueMessageDef))

    # List all streaming endpoints
    Write-Output "StartStreamingEndpoint: Getting all streaming endpoints ..."
    $listEndpointsPath = "/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.Media/mediaservices/$MediaServicesAccountName/streamingEndpoints?api-version=2021-06-01"
    $listEndpointsResponse = Invoke-AzRestMethod -Path $listEndpointsPath  -Method GET
    $streamingEndpoints = (ConvertFrom-Json $listEndpointsResponse.Content).value
    While (($streamingEndpoints.Count -eq 0) -or ($streamingEndpoints[0].properties.resourceState -eq "Starting")) {
        Write-Output "StartStreamingEndpoint: Waiting 10 seconds for an endpoint to be created ..."
        Start-Sleep -Seconds 10
        $listEndpointsResponse = Invoke-AzRestMethod -Path $listEndpointsPath  -Method GET
        $streamingEndpoints = (ConvertFrom-Json $listEndpointsResponse.Content).value
    }
    Write-Output "StartStreamingEndpoint: Streaming Endpoint created successfully!"

    if ($streamingEndpoints[0].properties.resourceState -ne "Running") {
        Write-Output "StartStreamingEndpoint: Enabling CDN for streaming endpoint..."
        $endpointProperties = @{}
        $endpointProperties["cdnEnabled"] = $true
        $endpointProperties["cdnProfile"] = $cdnProfileName
        $endpointProperties["cdnProvider"] = "StandardVerizon"
        $endpointPatchPayload = @{}
        $endpointPatchPayload["properties"] = $endpointProperties
        $endpointPatchPayloadJson = $endpointPatchPayload | ConvertTo-Json
        $patchEndpointPath = "/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.Media/mediaservices/$MediaServicesAccountName/streamingEndpoints/$($streamingEndpoints[0].name)?api-version=2021-06-01"
        $patchEndpointResponse = Invoke-AzRestMethod -Path $patchEndpointPath -Method PATCH -Payload $endpointPatchPayloadJson
        if ($patchEndpointResponse.StatusCode -eq 200) {
            Write-Output "StartStreamingEndpoint: CDN Endpoint enabled successfully!"
        }
        else {
            Throw "StartStreamingEndpoint: Error occurred while enabling CDN for streaming endpoint... Please start it manually and configure the CDN settings"
        }
		
        # Start the Media service streaming endpoint
        Write-Output "StartStreamingEndpoint: Starting the streaming endpoint ..."        
        $startEndpointPath = "/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.Media/mediaservices/$MediaServicesAccountName/streamingEndpoints/$($streamingEndpoints[0].name)/start?api-version=2021-06-01"
        $startEndpointResponse = Invoke-AzRestMethod -Path $startEndpointPath -Method POST
        if ($startEndpointResponse.StatusCode -eq 202) {
            Write-Output "StartStreamingEndpoint: Streaming endpoint has been started successfully !!!"
        }
        else {
            Throw "StartStreamingEndpoint: Error occurred while trying to start streaming endpoint ... Please start it manually and configure the CDN settings"
        }
    }

    # GET CDN endpoints and allow HTTPS only
    $CDNEndpoint = Get-AzCdnEndpoint -ResourceGroupName $ResourceGroupName -ProfileName $cdnProfileName
    While (!$CDNEndpoint -or $CDNEndpoint.ResourceState -ne "Running") {
        Write-Output "StartStreamingEndpoint: No running CDN endpoints found. Waiting for 10 seconds ..."
        Start-Sleep -Seconds 10
        $CDNEndpoint = Get-AzCdnEndpoint -ResourceGroupName $ResourceGroupName -ProfileName $cdnProfileName
    }
    Write-Output "StartStreamingEndpoint: CDN endpoint found. Configuring endpoint ..."
    
    Write-Output "StartStreamingEndpoint: Updating CDNEndpoint orgin settings (isHttpAllowed to false)"
	
	Update-AzCdnEndpoint -Name $CDNEndpoint.Name -ProfileName $cdnProfileName -ResourceGroupName $ResourceGroupName -IsHttpAllowed:$false
	
    Write-Output "StartStreamingEndpoint: Streaming and CDN endpoints configured successfully!"
    Add-StorageQueueMessage -Status 'Success' -storageQueue $Using:storageQueue -entity 'StreamingEndpoint' 
}

# Function to retry a block of script that is expected to fail randomly
Function RetryCommand {
    [CmdletBinding()]
    Param(
        [Parameter(Position = 0, Mandatory = $true)]
        [scriptblock]$ScriptBlock,

        [Parameter(Position = 1, Mandatory = $false)]
        [int]$maxRetries = 5
    )

    Begin {
        $retryCount = 0
    }

    Process {
        do {
            $retryCount++
            try {
                $ScriptBlock.Invoke()
                return
            }
            catch {
                Write-Error $_.Exception.InnerException.Message -ErrorAction Continue
            }
        } while ($retryCount -lt $maxRetries)

        # Throw an error after $maxRetries unsuccessful invocations
        Throw 'Execution failed.'
    }
}

# Function to add message to a storage queue
Function Add-StorageQueueMessage {
    Param(
        [Parameter(Mandatory = $true)][string]$Status,
        [Parameter(Mandatory = $true)][object]$storageQueue,
        [Parameter(Mandatory = $true)][object]$entity
    )
      
    $CustomMessage = @{   Id = "CreateDeployment"
        Status               = $Status
        Entity               = $entity
    } | ConvertTo-Json
    
    #Create a new message using a constructor of the CloudQueueMessage class
    $queueMessage = New-Object -TypeName "Microsoft.Azure.Storage.Queue.CloudQueueMessage,$($storageQueue.CloudQueue.GetType().Assembly.FullName)" `
        -ArgumentList $CustomMessage
        
    
    #Add a new message to the queue
    $storageQueue.CloudQueue.AddMessageAsync($queueMessage)
}

Function Disable-CreateDeployment {
    Param(
        [Parameter(Mandatory = $true)][string]$resourceGroupName,
        [Parameter(Mandatory = $true)][string]$functionAppName,
        [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable,
        [Parameter(Mandatory = $true)][string]$status,
        [Parameter(Mandatory = $true)][object]$storageQueue
    )

    Add-StorageQueueMessage -Status $status -storageQueue $storageQueue -entity 'CreateDeployment'
    Write-Output 'Disabling CreateDeployment function ...'

    # Setting the createUpdateFlag app setting to false.
    $functionAppSettingsHashTable['createUpdateFlag'] = 'False'
    $functionAppSettingsHashTable['AzureWebJobs.CreateDeployment.Disabled'] = 'true'
    $functionAppSettingsHashTable['createStatus'] = $status

    Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
}

Function Get-RedisConnectionString {
    Param (
        [Parameter(Mandatory = $true)][string]$resourceGroupName
    )

    Write-Output "Trying to get redis connection string";

    $redisCaches = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Cache/Redis" -ExpandProperties)
    $redisName = $redisCaches[0].Name

    $redisAccessKey = Get-AzRedisCacheKey -ResourceGroupName $resourceGroupName -Name $redisName

    $redisConnectionString = "$($redisName).redis.cache.windows.net:6380,password=$($redisAccessKey.PrimaryKey),ssl=True,abortConnect=False"
  
    $redisKVEntry = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString'

    Write-Output "Current redis connection string Id: $($redisKVEntry.Id)";
  
    ## If secret exists already (highly unlikely since new deployment),
    ## disable latest secret version
    ## Key vault secrets are protected by soft delete and purge protection, meaning
    ## once deleted, it will move to soft delete state and will only be automatically
    ## purged after the retention period (90d). In the meanwhile, no new secret can be created
    ## with same name. Hence, we should be only disabling the secrets and creating new versions
    if ($redisKVEntry) {
        Write-Output "Disabling current version of redis connection string secret";
        Update-AzKeyVaultSecret -VaultName $keyVaultName -Name "CacheConnectionString" -Enable $false;        
    }

    $redisConnectionVal = ConvertTo-SecureString -String $redisConnectionString -AsPlainText -Force
    $redisKVEntry = Set-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString' -SecretValue $redisConnectionVal
    
    Write-Output "Updated redis connection string key vault secret Id: $($redisKVEntry.Id)";
}

Function TriggerMCTStartupFunction {
    Param(
        [Parameter(Mandatory = $true)][string]$TaskFunctionAppName,
        [Parameter(Mandatory = $true)][string]$ResourceGroupName,
        [Parameter(Mandatory = $true)][string]$SubscriptionId
    )
    
    $keysEndpoint = "https://management.azure.com/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName/providers/Microsoft.Web/sites/$TaskFunctionAppName/host/default/listKeys?api-version=2018-11-01"
    $keysEndpointResponse = Invoke-AzRestMethod -Uri $keysEndpoint -Method POST
    $keys = $keysEndpointResponse.Content | ConvertFrom-Json
  
    $startupEndpoint = "https://$TaskFunctionAppName.azurewebsites.net/admin/functions/MCTStartup"
    Invoke-WebRequest -Uri $startupEndpoint -Method POST -Headers @{"x-functions-key" = "$($keys.masterKey)" } -ContentType "application/json" -Body '{ "input": "MCTStartup" }'
}

#endregion

$ErrorActionPreference = 'Stop'
$DebugPreference = 'Continue'
$MaxRunsForCreateDeploymentScript = 7
enum Status {
    Success
    Failed
}

# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job

Write-Output 'Initiating Sangam Deployment ...'

# Getting Subscription and resource group details
$subscriptionId = $env:SubscriptionId
$ResourceGroupName = $env:ResourceGroupName
$FalseText = 'False'
$TrueText = 'True'

$storageAccountContext = (Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $env:storageAccountName).Context

$storageQueueName = 'statusqueue'
$storageQueue = Get-AzStorageQueue -Name $storageQueueName -Context $storageAccountContext -ErrorAction SilentlyContinue
If (!$storageQueue) {
    $storageQueue = New-AzStorageQueue -Name $storageQueueName -Context $storageAccountContext
}

# Get Azure Function
$function = (Get-AzResource -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -notmatch '-tfa-' })[0]
$functionAppName = $function.Name

# Get variables from App Settings
$functionsAppSettings = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings

$createUpdateKey = 'createUpdateFlag'
$createUpdateValue = $FalseText;
$excludeDeployment = 'Failure-Anomalies-Alert-Rule*'

# create HashTable
$functionAppSettingsHashTable = @{ }
$functionsAppSettings | ForEach-Object { $functionAppSettingsHashTable.Add($_.Name, $_.value) }

#region Ensuring no existing ARM template deployments are active on the resource group
$deployments = Get-AzResourceGroupDeployment -ResourceGroupName $ResourceGroupName
$unsuccessfulDeployments = $deployments | Where-Object { ($_.ProvisioningState -ne "Succeeded" -and !($_.DeploymentName -like $excludeDeployment)) } | Measure-Object | Select-Object -ExpandProperty Count
$failedDeployments = $deployments | Where-Object { ($_.ProvisioningState -eq "Failed" -and !($_.DeploymentName -like $excludeDeployment)) } | Measure-Object | Select-Object -ExpandProperty Count

While (($unsuccessfulDeployments -ne 0) -and ($failedDeployments -eq 0)) {
    Write-Output 'ARM Template deployments are still active and have not yet failed. Waiting 10 more seconds ...'
    Start-Sleep -Seconds 10

    $deployments = Get-AzResourceGroupDeployment -ResourceGroupName $ResourceGroupName
    $unsuccessfulDeployments = $deployments | Where-Object { ($_.ProvisioningState -ne "Succeeded" -and !($_.DeploymentName -like $excludeDeployment)) } | Measure-Object | Select-Object -ExpandProperty Count
    $failedDeployments = $deployments | Where-Object { ($_.ProvisioningState -eq "Failed" -and !($_.DeploymentName -like $excludeDeployment)) } | Measure-Object | Select-Object -ExpandProperty Count
}

if ($failedDeployments -ne 0) {
    Write-Output 'Template deployment has failed ...' 
    Disable-CreateDeployment -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -status ([Status]::Failed).ToString() -storageQueue $storageQueue
}
#endregion

#region Validate number of runs of create deployment.
# placing the entire code in try-catch to avoid any unknown errors in this code which could terminate the entire script
try {
    $scriptStatsTableName = 'DeploymentScriptsRuns'
    $scriptStatsTable = (Get-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName -ErrorAction SilentlyContinue).CloudTable
    if (!$scriptStatsTable) {
        $scriptStatsTable = (New-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName).CloudTable
    }

    $statsPartitionKey = "CreateDeployment"
    $statsRowKey = "CreateDeployment"

    $statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
    if (!$statsRow) {
        Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1 }
        Write-Output "Number of runs : 1"
    }
    else {
        Write-Output "Number of runs completed : $($statsRow.Runs)"
        if ($statsRow.Runs -ge $MaxRunsForCreateDeploymentScript) {
            Write-Output 'Already done maximum allowed script runs.'
            Disable-CreateDeployment -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -status ([Status]::Failed).ToString() -storageQueue $storageQueue
        }
        else {
            $statsRow.Runs = $statsRow.Runs + 1
            $statsRow | Update-AzTableRow -Table $scriptStatsTable
        }
    }
}
catch {
    Write-Output "Not able to determine number of script runs. Continuing with the script ..."
}

If (($functionsAppSettings | Where-Object Name -eq $createUpdateKey | Measure-Object).Count -eq 0) {
    Write-Output 'Creating createUpdateFlag configuration setting in Azure Function ...'
    $functionAppSettingsHashTable[$createUpdateKey] = $TrueText
    $createUpdateValue = $TrueText
}
Else {
    $createUpdateValue = ($functionsAppSettings | Where-Object Name -eq $createUpdateKey).Value
    Write-Output ('createUpdateFlag value {0} ...' -f $createUpdateValue)
}

Write-Output 'Validating createUpdateFlag app setting ...'
If ($createUpdateValue -eq $FalseText) { Throw 'Exception! You can run this script only Once!' }
#endregion

Write-Output 'Validating variables ...'
foreach ($Variables in $functionsAppSettings) {
    Switch ($Variables.Name) {
        webSiteName { $webSiteName = GetValidateParameter -Variable $Variables.Value }
        identityType { $identityType = GetValidateParameter -Variable $Variables.Value }
        webSiteAdmin { $webSiteAdmin = GetValidateParameter -Variable $Variables.Value }
        storageAccountName { $storageAccountName = GetValidateParameter -Variable $Variables.Value }
        azureADClientId { $azureADClientId = GetValidateParameter -Variable $Variables.Value }
        azureADTenantId { $azureADTenantId = GetValidateParameter -Variable $Variables.Value }
        azureADTenantName { $azureADTenantName = GetValidateParameter -Variable $Variables.Value }
        azureADB2CClientId { $azureADB2CClientId = GetValidateParameter -Variable $Variables.Value }
        azureADB2CTenantName { $azureADB2CTenantName = GetValidateParameter -Variable $Variables.Value }
        azureADB2CAuthPolicy { $azureADB2CAuthPolicy = GetValidateParameter -Variable $Variables.Value }
        keyVaultName { $keyVaultName = GetValidateParameter -Variable $Variables.Value }
        databaseName { $databaseName = GetValidateParameter -Variable $Variables.Value }
        sqlserverName { $sqlserverName = GetValidateParameter -Variable $Variables.Value }
        mediaServicesAccountName { $mediaServiceAccountName = GetValidateParameter -Variable $Variables.Value }
        cdnProfileName { $cdnProfileName = GetValidateParameter -Variable $Variables.Value }
        appInsightsName { $appInsightsName = GetValidateParameter -Variable $Variables.Value }
    }
}

# Stopping staging web app slot
Write-Output 'Stopping staging web app slot ...'
Stop-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot 'staging'

#region Getting front door rules engine configuration
Write-Output 'Getting front door rules engine configuration ...'
$frontDoor = Get-AzFrontDoor -ResourceGroupName $ResourceGroupName -Name $webSiteName
$rulesEngines = Get-AzFrontDoorRulesEngine -ResourceGroupName $ResourceGroupName -FrontDoorName $webSiteName

# Adding rules engine to front door routing rule
Write-Output 'Adding rules engine to front door routing rule ...'
$frontDoor.RoutingRules[0].RulesEngineId = $rulesEngines[0].Id
Set-AzFrontDoor -InputObject $frontDoor

$storageAccount = Get-AzResource -ResourceGroupName $ResourceGroupName -Name $storageAccountName

# Initiating background job for starting CDN enabled streaming endpoints
$AddStorageQueueMessageDef = "Function Add-StorageQueueMessage { ${Function:Add-StorageQueueMessage} }"
Start-ThreadJob -Name 'StartStreamingEndpoint' $Function:StartStreamingEndpoint -ArgumentList $ResourceGroupName, $subscriptionId, $mediaServiceAccountName, $storageQueue, $cdnProfileName
#endregion

# $PublicIPs here is the comma-separated list of possible IP addresses for the Azure Function   
$PublicIPs = $function.Properties.possibleOutboundIpAddresses

# Publishing databases
Publish-Database -ResourceGroupName $ResourceGroupName -keyvaultName $keyvaultName -databaseName $databaseName -sqlserverName $sqlserverName -publicIPs $PublicIPs -webSiteAdmin $webSiteAdmin -storageQueue $storageQueue

#region Setting up log container and app insight export.
# Note note sure if we still need this.
$variableLogSAS = 'LogsSASUrl'
[String]$DeploymentDateTime = Get-Date -Format u

Write-Output 'Enabling diagnostic logs ...'
$logsContainerName = 'diagnosticlogs'
$container = Get-AzStorageContainer -Name $logsContainerName -Context $storageAccountContext -ErrorAction SilentlyContinue
If (!$container) {
    New-AzStorageContainer -Name $logsContainerName -Context $storageAccountContext
}

# Create container SAS Url
$containerUrl = (Get-AzStorageContainer -Context $storageAccountContext -Name $logsContainerName).CloudBlobContainer.Uri.AbsoluteUri

If (!(Get-AzKeyVaultSecret -VaultName $keyVaultName -Name $variableLogSAS)) {
    $diagnosticLogsSAS = New-AzStorageContainerSASToken -Name $logsContainerName -Permission rwdl -StartTime (Get-Date) -ExpiryTime (Get-Date).AddYears(10) -Context $storageAccountContext
    $diagnosticLogsUrl = $containerUrl + $diagnosticLogsSAS
    $diagnosticLogsUrlSecure = $diagnosticLogsUrl | ConvertTo-SecureString -AsPlainText -Force
    
    Write-Output 'Updating LogsSASUrl in keyvault ...'
    Set-Secret -keyVaultName $keyVaultName -Variable $variableLogSAS -SecretValue $diagnosticLogsUrlSecure | Out-Null
}

try {
    RetryCommand -ScriptBlock {
        # Get-AzApplicationInsightsContinuousExport returns unauthorized randomly, hence putting this inside retry
        If (!(Get-AzApplicationInsightsContinuousExport -ResourceGroupName $ResourceGroupName -Name $appInsightsName)) {
            # Enabling Application Insights Continuous Export
            Write-Output 'Enabling Application Insights Continuous Export ...'

            # Creating SAS Tokens for Application Insights' Continuous export
            $storageSAS = New-AzStorageContainerSASToken -Name $logsContainerName -Permission w -StartTime (Get-Date) -ExpiryTime (Get-Date).AddYears(10) -Context $storageAccountContext
            $storageSASUri = $containerUrl + $storageSAS

            New-AzApplicationInsightsContinuousExport -ResourceGroupName $ResourceGroupName -Name $appInsightsName -DocumentType "Request", "Exception", "Custom Event" -StorageAccountId $storageAccount.ResourceId -StorageLocation $storageAccount.Location -StorageSASUri $storageSASUri
        }
    }

    Add-StorageQueueMessage -Status ([Status]::Success).ToString() -storageQueue $storageQueue -entity 'ApplicationInsightsContinuousExport' 
}
catch {
    Write-Output 'Application Insights Continuous Export configuration failed'
    Add-StorageQueueMessage -Status ([Status]::Failed).ToString() -storageQueue $storageQueue -entity 'ApplicationInsightsContinuousExport' 
}
#endregion

[hashtable]$appSettingsHashTable = @{ }

#region Identity provider. Validate variables required for identityType deployment
switch ($identityType) {
    AzureAD {
        GetValidateParameter -Variable $azureADClientId
        GetValidateParameter -Variable $azureADTenantId
        GetValidateParameter -Variable $azureADTenantName
    }
    AzureADB2C {
        GetValidateParameter -Variable $azureADB2CClientId
        GetValidateParameter -Variable $azureADB2CTenantName
        GetValidateParameter -Variable $azureADB2CAuthPolicy
    }
}

# Identitytype parameters
Switch ($identityType) {
    AzureADB2C {
        $AzureADB2CExternalAuthClientId = $azureADB2CClientId
        $AzureADB2CExternalAuthTenant = $azureADB2CTenantName
        $AzureADB2CExternalAuthPolicy = $azureADB2CAuthPolicy
        $appSettingsHashTable['idpSelection'] = 1
        $appSettingsHashTable['idp:AzureADB2CExternalAuthClientId'] = $AzureADB2CExternalAuthClientId
        $appSettingsHashTable['idp:AzureADB2CExternalAuthTenant'] = $AzureADB2CExternalAuthTenant
        $appSettingsHashTable['idp:AzureADB2CExternalAuthPolicy'] = $AzureADB2CExternalAuthPolicy
        $appSettingsHashTable['ida:AuthClientId'] = $AzureADB2CExternalAuthClientId
    }
    Phone {
        If (!(Get-AzKeyVaultSecret -VaultName $keyVaultName -Name PhoneExternalAuthClientSecret)) {
            Write-Output 'Generating Phone authentication credentials ...'
            $PhoneAuthResponse = Get-PhoneAuthCreds -webSiteName $webSiteName
            If ($PhoneAuthResponse) {
                Write-Output 'Phone auth credentials generated successfully!'
                $PhoneExternalAuthClientId = (ConvertFrom-Json $PhoneAuthResponse.Content).ClientID | ConvertTo-SecureString -AsPlainText -Force
                $PhoneExternalAuthClientSecret = (ConvertFrom-Json $PhoneAuthResponse.Content).ClientSecret | ConvertTo-SecureString -AsPlainText -Force
            }
            Else {
                Throw 'Error while generating the Phone auth tokens. Please contact the Sangam support team.'
            }
            
            Set-Secret -keyVaultName $keyVaultName -Variable 'PhoneExternalAuthClientId' -SecretValue $PhoneExternalAuthClientId | Out-Null
            Set-Secret -keyVaultName $keyVaultName  -Variable 'PhoneExternalAuthClientSecret' -SecretValue $PhoneExternalAuthClientSecret | Out-Null            
        }

        $PhoneExternalAuthClientIdSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name PhoneExternalAuthClientId
        $appSettingsHashTable['idpSelection'] = 2
        $appSettingsHashTable['idp:PhoneExternalAuthClientId'] = "@Microsoft.KeyVault(SecretUri=$($PhoneExternalAuthClientIdSecret.Id))"
        $appSettingsHashTable['ida:AuthClientId'] = "@Microsoft.KeyVault(SecretUri=$($PhoneExternalAuthClientIdSecret.Id))"
    }
    AzureAD {
        $AzureADExternalAuthClientId = $azureADClientId
        $AzureADExternalAuthTenant = $azureADTenantName + ".onmicrosoft.com"
        $AzureADExternalAuthTenantId = $azureADTenantId
        $appSettingsHashTable['idpSelection'] = 4
        $appSettingsHashTable['idp:AzureADExternalAuthClientId'] = $AzureADExternalAuthClientId
        $appSettingsHashTable['idp:AzureADExternalAuthTenant'] = $AzureADExternalAuthTenant
        $appSettingsHashTable['idp:AzureADExternalAuthTenantIds'] = $AzureADExternalAuthTenantId
        $appSettingsHashTable['ida:AuthClientId'] = $AzureADExternalAuthClientId
    }
}
#endregion

If (!(Get-AzKeyVaultCertificate -VaultName $keyVaultName -Name $webSiteName)) {
    Write-Output 'Creating self signed Key Vault certificate for media services AES encryption ...'
    $keyVaultCert = New-AzureKeyVaultCert -keyVaultName $keyVaultName -webSiteName $webSiteName
}

Write-Output 'Getting certificate details ...'
$keyVaultCertificate = Get-AzKeyVaultCertificate -VaultName $keyVaultName -Name $webSiteName

# Getting secrets from the keyvault
Write-Output 'Getting secret references from the KeyVault ...'
$AzureADB2CExternalAuthClientSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name AzureADB2CExternalAuthClientSecret
$AzureADExternalAuthClientSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name AzureADExternalAuthClientSecret
$PhoneExternalAuthClientSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name PhoneExternalAuthClientSecret
$diagnosticLogsUrlSecret = Get-AzKeyVaultSecret -VaultName $keyVaultName -Name $variableLogSAS

# Configuring appsettings for both staging and production
Write-Output 'Configuring appsettings for both staging and production slots ...'
$appSettingsHashTable['DIAGNOSTICS_AZUREBLOBRETENTIONINDAYS'] = '28'
$appSettingsHashTable['DIAGNOSTICS_AZUREBLOBCONTAINERSASURL'] = $diagnosticLogsUrlSecret.SecretValueText
$appSettingsHashTable['idp:PhoneExternalAuthClientSecret'] = If ($PhoneExternalAuthClientSecret) { $PhoneExternalAuthClientSecret.Id } else { '' }
$appSettingsHashTable['idp:AzureADB2CExternalAuthClientSecret'] = If ($AzureADB2CExternalAuthClientSecret) { $AzureADB2CExternalAuthClientSecret.Id } else { '' }
$appSettingsHashTable['idp:AzureADExternalAuthClientSecret'] = If ($AzureADExternalAuthClientSecret) { $AzureADExternalAuthClientSecret.Id } else { '' }
$appSettingsHashTable['AppVersion'] = $DeploymentDateTime
$appSettingsHashTable['WebSiteName'] = $webSiteName
$appSettingsHashTable['CertificateName'] = $keyVaultCertificate.Name
$appSettingsHashTable['AndroidDataScheme'] = $webSiteName
$appSettingsHashTable['ContentEndpoint'] = "https://$webSiteName.azurefd.net/storage"
$appSettingsHashTable['IsDeploymentStartup'] = $FalseText

# Creating local directory and storage container to store logs
# Not sure why we are creating a local diractory, storing logs in a file and then
# exporting then to app insight through sync.
New-Item -Path "$env:HOME" -Name "CreateDeployment" -ItemType "Directory" -Force
$createDeploymentLogsContainerName = 'createdeployment'
$container = Get-AzStorageContainer -Name $createDeploymentLogsContainerName -Context $storageAccountContext -ErrorAction SilentlyContinue
If (!$container) {
    New-AzStorageContainer -Name $createDeploymentLogsContainerName -Context $storageAccountContext
}

Write-Output 'Waiting for the background database deployment job to finish ...'
$databaseJob = Get-Job -Name $databaseName

While ($databaseJob.State -eq 'NotStarted') {
    Set-Message -Message "Production database job has not started yet. Waiting to retrieve status ..."
    Start-Sleep 5
}

$databaseJobFileName = "$databaseName.log"
$databaseJobLogsPath = "$env:HOME\CreateDeployment\$databaseJobFileName"

# Gets the results of the database background job.
$databaseJob | Receive-Job -Keep -OutVariable outputLog -InformationVariable infoLog -ErrorVariable errorLog -ErrorAction SilentlyContinue
$outputLog + $infoLog + $errorLog | Set-Content $databaseJobLogsPath
Set-AzStorageBlobContent -Container $createDeploymentLogsContainerName -File $databaseJobLogsPath -Blob $databaseJobFileName -Context $storageAccountContext -Force

$databaseJob | Wait-Job | Receive-Job -OutVariable outputLog -InformationVariable infoLog -ErrorVariable errorLog -ErrorAction SilentlyContinue
$outputLog + $infoLog + $errorLog | Set-Content $databaseJobLogsPath
Set-AzStorageBlobContent -Container $createDeploymentLogsContainerName -File $databaseJobLogsPath -Blob $databaseJobFileName -Context $storageAccountContext -Force

While ($databaseJob.State -ne 'Completed' ) {
    Set-Message -Message "Production database job did not finish successfully. Retrying ..."
    Start-Sleep 30
}

Write-Output 'Waiting for the background streaming endpoint job to finish ...'
$streamingEndpointJob = Get-Job -Name StartStreamingEndpoint
$streamingEndpointJobFileName = "StartStreamingEndpoint.log"
$streamingEndpointJobLogsPath = "$env:HOME\CreateDeployment\$streamingEndpointJobFileName"

$streamingEndpointJob | Receive-Job -Keep -OutVariable outputLog -InformationVariable infoLog -ErrorVariable errorLog -ErrorAction SilentlyContinue
$outputLog + $infoLog + $errorLog | Set-Content $streamingEndpointJobLogsPath
Set-AzStorageBlobContent -Container $createDeploymentLogsContainerName -File $streamingEndpointJobLogsPath -Blob $streamingEndpointJobFileName -Context $storageAccountContext -Force
$streamingEndpointJob | Wait-Job | Receive-Job -OutVariable outputLog -InformationVariable infoLog -ErrorVariable errorLog -ErrorAction SilentlyContinue
$outputLog + $infoLog + $errorLog | Set-Content $streamingEndpointJobLogsPath
Set-AzStorageBlobContent -Container $createDeploymentLogsContainerName -File $streamingEndpointJobLogsPath -Blob $streamingEndpointJobFileName -Context $storageAccountContext -Force

If ($databaseJob.State -ne 'Completed' -or $streamingEndpointJob.State -ne 'Completed') {
    Throw "One or more background jobs did not finish successfully. Retrying ..."
}

# Triggering startup operations
$TaskFunctionApp = Get-AzFunctionApp -ResourceGroupName $ResourceGroupName | Where-Object Name -Match '-tfa-'
if ($TaskFunctionApp) {
    $versionUpgraded = $false
    $tryCount = 0
    $maxTryCount = 3

    # Adding retry logic in case version upgrade fails
    while (-not($versionUpgraded) -and $tryCount -lt $maxTryCount) {

        Write-Output 'Triggering MCT Startup function ...'
        TriggerMCTStartupFunction -TaskFunctionAppName $TaskFunctionApp.Name -ResourceGroupName $ResourceGroupName -SubscriptionId $subscriptionId

        $tryCount = $tryCount + 1 
    
        # Sleep to ensure completion of the version upgrade
        Start-Sleep 60

        ## region app service slots config update
        $stagingAppSettingsHashTable = @{ }
        $resource = Invoke-AzResourceAction -ResourceGroupName $ResourceGroupName -ResourceType Microsoft.Web/sites/slots/config -ResourceName ('{0}/staging/appsettings' -f $webSiteName) -Action list -Force
        $applicationSettingsList = $resource.Properties
        $applicationSettingsList | Get-Member -MemberType NoteProperty | ForEach-Object { $stagingAppSettingsHashTable[$_.Name] = $applicationSettingsList.($_.Name) }
        $appSettingsHashTable.Keys | ForEach-Object { $stagingAppSettingsHashTable[$_] = $appSettingsHashTable[$_] }
        Write-Output 'Listing all staging appsettings ...'
        $appsettings = $stagingAppSettingsHashTable | ConvertTo-Json
        $appsettings

        $stagingWebAppSlotConnectionStringsHashTable = @{ }
        $stagingWebAppSlot = Get-AzWebAppSlot -ResourceGroupName $ResourceGroupName -Name $webSiteName -Slot 'staging'
        $stagingWebAppSlot.SiteConfig.ConnectionStrings | ForEach-Object { $stagingWebAppSlotConnectionStringsHashTable += @{ $_.Name = @{ Type = $_.Type.ToString(); Value = $_.ConnectionString } } }

        # since they are merely key vault secret resource URIs, it is safe to trace them in
        # application insights
        Write-Output "Listing all staging web app slot connection strings key vault references"
        $stagingWebAppSlotConnectionStrings = $stagingWebAppSlotConnectionStringsHashTable | ConvertTo-Json
        $stagingWebAppSlotConnectionStrings

        $cacheConnectionString = ''

        #if app settings has DistributedCacheEnabled, create Redis connection key.
        if ($stagingAppSettingsHashTable.ContainsKey('DistributedCacheEnabled') -and $stagingAppSettingsHashTable['DistributedCacheEnabled'] -eq $true) {
            Get-RedisConnectionString -resourceGroupName $ResourceGroupName;

            $cacheConnectionString = (Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString').Id;
    
            Write-Output "Successfully fetched redis connection string key vault secret Uri for staging: $($cacheConnectionString)";

            ## connection string key vault URI validation
            if (-not [string]::IsNullOrEmpty($cacheConnectionString)) {
                $stagingWebAppSlotConnectionStringsHashTable['CacheConnectionString'] = @{ Type = 'Custom'; Value = $cacheConnectionString }
            }    

            Write-Output "Updating staging web app slot config connection strings"
            Set-AzWebAppSlot -ResourceGroupName $resourceGroupName -Name $webSiteName -Slot "staging" -ConnectionStrings $stagingWebAppSlotConnectionStringsHashTable
        }

        # Updating the Staging webapp config appsettings ...
        Write-Output 'Updating the Staging webapp config appsettings ...'
        New-AzResource -PropertyObject $stagingAppSettingsHashTable -ResourceGroupName $ResourceGroupName -ResourceType Microsoft.Web/sites/slots/config -ResourceName ('{0}/staging/appsettings' -f $webSiteName) -Force

        $prodAppSettingsHashTable = @{ }
        $resource = Invoke-AzResourceAction -ResourceGroupName $ResourceGroupName -ResourceType Microsoft.Web/sites/config -ResourceName ('{0}/appsettings' -f $webSiteName) -Action list -Force
        $applicationSettingsList = $resource.Properties
        $applicationSettingsList | Get-Member -MemberType NoteProperty | ForEach-Object { $prodAppSettingsHashTable[$_.Name] = $applicationSettingsList.($_.Name) }
        $appSettingsHashTable.Keys | ForEach-Object { $prodAppSettingsHashTable[$_] = $appSettingsHashTable[$_] }

        Write-Output 'Listing all production appsettings ...'
        $appsettings = $prodAppSettingsHashTable | ConvertTo-Json
        $appsettings

        $prodWebAppSlotConnectionStringsHashTable = @{ };
        $prodWebApp = Get-AzWebApp -ResourceGroupName $ResourceGroupName -Name $webSiteName;
        $prodWebApp.SiteConfig.ConnectionStrings | ForEach-Object { $prodWebAppSlotConnectionStringsHashTable += @{ $_.Name = @{ Type = $_.Type.ToString(); Value = $_.ConnectionString } } }

        # since they are merely key vault secret resource URIs, it is safe to trace them in
        # application insights
        Write-Output "Listing all production web app slot config connection strings"
        $prodWebAppSlotConnectionStringsHashTable | ConvertTo-Json

        if ($prodAppSettingsHashTable.ContainsKey('DistributedCacheEnabled') -and $prodAppSettingsHashTable['DistributedCacheEnabled'] -eq $true) {
            # update CacheConnectionString in prod app settings as well.
            $cacheConnectionString = (Get-AzKeyVaultSecret -VaultName $keyVaultName -Name 'CacheConnectionString').Id;

            Write-Output "Successfully fetched redis connection string key vault secret Uri for prod: $($cacheConnectionString)";

            if (-not [string]::IsNullOrEmpty($cacheConnectionString)) {
                $prodWebAppSlotConnectionStringsHashTable['CacheConnectionString'] = @{ Type = 'Custom'; Value = $cacheConnectionString };
            }    

            Write-Output "Updating production web app config connection strings";
            Set-AzWebApp -ResourceGroupName $resourceGroupName -Name $webSiteName -ConnectionStrings $prodWebAppSlotConnectionStringsHashTable;
        }

        # Updating the production webapp config appsettings ...
        Write-Output 'Updating the production webapp config appsettings ...'
        New-AzResource -PropertyObject $prodAppSettingsHashTable -ResourceGroupName $ResourceGroupName -ResourceType Microsoft.Web/sites/config -ResourceName ('{0}/appsettings' -f $webSiteName) -Force
        
        ## endregion

        # Sleep to ensure app starts successfully
        Start-Sleep 60

        try {
            $Uri = "https://$webSiteName.azurefd.net/api/v1/deployment/info"

            $versionResponse = Invoke-RestMethod -Uri $Uri -Method Get

            if ( $versionResponse.DatabaseVersion -notmatch "1.3.0" ) {
                $versionUpgraded = $true
            }
            else {
                Write-Output "Version upgrade not complete. Retriggering the function."
            }
        }
        catch {
            Write-Output "Version upgrade not complete. Retriggering the function."
        }
    }

    If (-not($versionUpgraded)) {
        Throw "Version upgrade failed. Retrying ..."
    }
}

# Purge CDN cache for all existing content files
Remove-AzFrontDoorContent -ResourceGroupName $ResourceGroupName -Name $webSiteName -ContentPath "/*"

Write-Output 'Script execution completed successfully!!!'

Disable-CreateDeployment -resourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -status ([Status]::Success).ToString() -storageQueue $storageQueue