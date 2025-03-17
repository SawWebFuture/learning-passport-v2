# Input bindings are passed in via param block.
param([hashtable] $QueueItem, $TriggerMetadata)
Function Get-MSITokenForResource {
    Param(
        [Parameter(Mandatory = $true)][string]$resourceName
    )

    $MSITokenEndpoint = $env:MSI_ENDPOINT + "?resource=" + $resourceName + "&api-version=2017-09-01"
    $MSITokenResponse = Invoke-RestMethod -Method GET -Uri $MSITokenEndpoint -Headers @{"Secret" = "$env:MSI_SECRET" }
    $AccessToken = $MSITokenResponse.access_token
    return $AccessToken;
}
Function Push-DeploymentsLogs {
    Param(
        [Parameter(Mandatory = $true)][string]$webSiteName,
        [Parameter(Mandatory = $true)][hashtable]$DeploymentDetails,
        [Parameter(Mandatory = $true)][string]$accessToken
    )

    $LogsRequestValidationUrl = "https://managedeployments.azurewebsites.net/api/v1/logs/" + $webSiteName 

    $Id = $DeploymentDetails.Id
    if ([string]::IsNullOrWhiteSpace($DeploymentDetails.Id)) {
        $Id = [guid]::NewGuid() 
    }
    
    $LogParams = @{ 
        id   = $Id
        Logs = @(
            @{
                Entity = $DeploymentDetails.Entity
                Status = $DeploymentDetails.Status
                Error  = $DeploymentDetails.Error
            })
    }
    
    $headers = @{ }
    $headers["Authorization"] = "Bearer $accessToken"
    $LogParamsBody = (ConvertTo-Json $LogParams)

    #Get the response code
    $LogsRequestValidationUrlResponseCode = (Invoke-WebRequest $LogsRequestValidationUrl -Method Post -Body $LogParamsBody -UseBasicParsing -ContentType 'Application/json' -Headers $headers).statuscode
 
    return $LogsRequestValidationUrlResponseCode
}

$webSiteName = $env:webSiteName
$deploymentLogStatus = ([Status]::Failed).ToString() #Initializing the status as Failed
$deploymentLogRetries = 0
$MaxRetriesForPostingDeploymentLogs = 2
enum Status {
    Success
    Failed
}

while (($deploymentLogStatus -eq ([Status]::Failed).ToString()) -and ($deploymentLogRetries -le $MaxRetriesForPostingDeploymentLogs)) {
    try {
        #Generating MSI token
        Write-Host 'Generating MSI Tokens ...'
        $accessToken = Get-MSITokenForResource -resourceName 'https%3A%2F%2Frest.media.azure.net'
        # Sending deployment logs to server
        Write-Host 'Sending logs to server.. '
        $LogsRequestValidationUrlResponseCode = Push-DeploymentsLogs -webSiteName $webSiteName -DeploymentDetails $QueueItem  -accessToken $accessToken

        If (!$LogsRequestValidationUrlResponseCode -or ($LogsRequestValidationUrlResponseCode -ne 200)) {
            $deploymentLogRetries = $deploymentLogRetries + 1
            $deploymentLogStatus = ([Status]::Failed).ToString()
            Start-Sleep -Seconds 30
        }
        else {
            $deploymentLogStatus = ([Status]::Success).ToString()
        }
    }
    catch {
        $deploymentLogRetries = $deploymentLogRetries + 1
        $deploymentLogStatus = ([Status]::Failed).ToString()
        Start-Sleep -Seconds 30
    }
}

# When the queue trigger function fails, Azure Functions retries the function up to five times for a given queue message, including the first try.
# If all five attempts fail, the functions runtime adds a message to a queue named statusqueue-poison.
# To handle poison messages manually, we can check the dequeueCount of the queue message.
If ($deploymentLogStatus -eq ([Status]::Failed).ToString()) {
    throw "Some error occured while posting deployment logs, the log is added to statusqueue-poison"
}

Write-Host "Log send at time: $($TriggerMetadata.InsertionTime)"