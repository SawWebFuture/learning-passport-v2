# Input bindings are passed in via param block.
param( $Timer)
# Get the current universal time in the default string format
$currentUTCtime = (Get-Date).ToUniversalTime()
# The 'IsPastDue' porperty is 'true' when the current function invocation is later than scheduled.
if ($Timer.IsPastDue) {
  Write-Host "PowerShell timer is running late!"
}
# Write an information log with the current time.
Write-Host "PowerShell timer trigger function ran! TIME: $currentUTCtime"

Function SetMessage {
  Param( [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Message)
  Process { 
    Write-Output $Message
    Write-Debug $Message
  }
}

Function Get-StorageTable {
  Param(
    [Parameter(Mandatory = $true)][string]$connectionString,
    [Parameter(Mandatory = $true)][string]$tableName
  )

  $ctx = New-AzStorageContext -ConnectionString $connectionString

  return (Get-AzStorageTable –Name $tableName –Context $ctx).CloudTable
}

Function Get-ValidDeployments {
  Param(
    [Parameter(Mandatory = $true)][Object]$cloudTable,
    [Parameter(Mandatory = $true)][string]$query
  )

  $validDeployments = Get-AzTableRow -table $cloudTable -customFilter $query

  $strValidDeployments = $validDeployments | ForEach-Object {$_.WebsiteName}

  $strValidDeployments = $strValidDeployments | Select-Object -Unique

  return $strValidDeployments
}

Function PingHealthEndpoint {
  Param(
    [Parameter(Mandatory = $true)][string]$websiteName
  )

  $endpoint = "https://$websiteName.azurewebsites.net/api/v1/certificates/health"

  $code = 0
  $errorResponse = ""

  try {
    $response = Invoke-WebRequest -Method "Get" -Uri $endpoint -TimeoutSec 15

    $responseJson = $response.Content | ConvertFrom-Json
    $code = $responseJson.Status

    if ($code -eq 2) {
      $errorResponse = $responseJson.Error
    }
  }
  catch {

    if(-not($_.Exception.Response.StatusCode.value__)) {

        if($_.Exception.Message -match "Timeout") {
            $code = 1
        }
        else {
            $code = -1
        }
    }
    else {
      $code = $_.Exception.Response.StatusCode.value__
    }
  }
  return ($code, $errorResponse)
}

Function SendList {
  Param(
  [Parameter(Mandatory = $true)][string[]]$DeploymentsRed,
  [Parameter(Mandatory = $true)][string[]]$DeploymentsYellow,
  [Parameter(Mandatory = $true)][string]$uri
)

  $method = "POST"

  # API headers
  $headers = @{
              "Content-Type" = "application/json"
              }
  
  $JSONbody = @{
    DeploymentsRed = $DeploymentsRed
    DeploymentsYellow = $DeploymentsYellow
  }

  $body = (ConvertTo-Json -InputObject $JSONbody -Depth 3 -Compress)

  # Execute the REST API
  Invoke-RestMethod -Uri $URI -Method $method -Headers $headers -Body $body
  
}

Function CheckHealth {

  $deploymentsQuery = $env:DeploymentsQuery
  $deploymentsTableName = $env:DeploymentsTableName
  $deploymentsConnectionString = $env:DeploymentsConnectionString
  $stateConnectionString = $env:StateConnectionString
  $stateTableName = $env:StateTableName
  $internalTableName = $env:InternalTableName
  $unhealthyQuery = $env:UnhealthyQuery
  $sendEmailUri = $env:SendEmailUri
  $parallelThreads = $env:ParallelThreads
  $whitelistedDeployments = $env:WhitelistedDeployments

  $funcDef1 = $function:PingHealthEndpoint.ToString()
  $funcDef2 = $function:SetMessage.ToString()

  SetMessage "Getting the tables for storing state"

  $stateTable = Get-StorageTable -connectionString $stateConnectionString -tableName $stateTableName
  $internalTable = Get-StorageTable -connectionString $stateConnectionString -tableName $internalTableName

  SetMessage "Getting Valid Deployments"

  $deploymentsTable = Get-StorageTable -connectionString $deploymentsConnectionString -tableName $deploymentsTableName

  $validDeploymentsArray = @()
  $validDeploymentsArray += Get-ValidDeployments -cloudTable $deploymentsTable -query $deploymentsQuery

  SetMessage "Getting Existing Deployments"

  $existingDeployments = @()
  $existingDeployments = Get-AzTableRow -table $internalTable

  $noOfDeployments = $validDeploymentsArray.Count

  SetMessage "Checking certificate health of $noOfDeployments deployments"

  0..($noOfDeployments - 1) | ForEach-Object -Parallel { 

    $function:PingHealthEndpoint = $using:funcDef1
    $function:SetMessage = $using:funcDef2

    $stateTable = $using:stateTable
    $validDeployments = $using:validDeploymentsArray
    $internalTable = $using:internalTable
    $existingDeployments = $using:existingDeployments

    $websiteName = $validDeployments[$_]
    $state = "Healthy"
    $statusCode = "0"
    # $errorResponse = ""

    ($response, $errorResponse) = PingHealthEndpoint -websiteName $websiteName

    $responseCode = [int]$response[-1]

    SetMessage "$websiteName $_ $responseCode"

    if ($responseCode -eq -1) {
      $state = "Deleted"
      $statusCode = "404"

      $filter = "PartitionKey eq '$websiteName'"
      $entityToDelete = Get-AzTableRow -table $stateTable -customFilter $filter

      $entityToDelete | Remove-AzTableRow -table $stateTable
    }
    elseif ($responseCode.ToString().StartsWith("0")) {      
      $state = "Healthy"
      $statusCode = "0"

      $filter = "PartitionKey eq '$websiteName'"
      $entityToDelete = Get-AzTableRow -table $stateTable -customFilter $filter

      $entityToDelete | Remove-AzTableRow -table $stateTable
    }
    elseif ($responseCode.ToString().StartsWith("1")) {      
      $state = "Unhealthy"
      $statusCode = "1"
    }
    elseif ($responseCode.ToString().StartsWith("2")) {      
      $state = "Unhealthy"
      $statusCode = "2"
    }
    elseif ($responseCode.ToString().StartsWith("429")) {      
        $state = "Healthy"
        $statusCode = "0"
    }
    elseif ($responseCode.ToString().StartsWith("403")) {      
      $state = "Stopped"
      $statusCode = "403"
    }
    elseif ($responseCode.ToString().StartsWith("500")) {      
      $state = "InternalServerError"
      $statusCode = "500"
    }

    $existingDeployment = ($existingDeployments | Where-Object { $_.PartitionKey -eq $websiteName })

    if($existingDeployment) {
      $existingDeployment[0].State = $state
      $existingDeployment[0].StatusCode = $statusCode
      $existingDeployment[0].ErrorResponse = $errorResponse
      $existingDeployment[0] | Update-AzTableRow -table $internalTable | Out-Null
    }
    else {
      Add-AzTableRow -table $internalTable -partitionKey $validDeployments[$_] -rowKey $validDeployments[$_] -property @{"State"=$state;"StatusCode"=$statusCode;"ErrorResponse"=$errorResponse} | Out-Null
    }

  } -ThrottleLimit $parallelThreads 

  SetMessage "Get the state of the certificate health of the deployments previously"

  $existingStates = Get-AzTableRow -table $stateTable
  $currentStates = Get-AzTableRow -table $internalTable

  SetMessage "Set the state of the valid deployments and check for certificate unhealthy deployments"

  0..($noOfDeployments - 1) | ForEach-Object -Parallel { 

    $function:SetMessage = $using:funcDef2

    $validDeployments = $using:validDeploymentsArray
    $existingStates = $using:existingStates
    $currentStates = $using:currentStates
    $stateTable = $using:stateTable

    $websiteName = $validDeployments[$_]
    $existingState = ($existingStates | Where-Object { $_.PartitionKey -eq $websiteName })
    $currentState = ($currentStates | Where-Object { $_.PartitionKey -eq $websiteName })

    SetMessage "$websiteName $_"

    if($existingState -and $currentState[0].State -eq "Unhealthy") {
      $existingState[0].CertificateHealthCheckFailures = $existingState[0].CertificateHealthCheckFailures + 1
      $existingState[0].StatusCode = $currentState[0].StatusCode
      $existingState[0].ErrorResponse = $currentState[0].ErrorResponse
      $existingState[0] | Update-AzTableRow -table $stateTable | Out-Null
    }
    elseif ($existingState -and $currentState.State -eq "Healthy") {
      $existingState[0].CertificateHealthCheckFailures = 0
      $existingState[0].StatusCode = $currentState[0].StatusCode
      $existingState[0].ErrorResponse = $currentState[0].ErrorResponse
      $existingState[0] | Update-AzTableRow -table $stateTable | Out-Null
    }
    elseif ($currentState.State -eq "Healthy") {
      Add-AzTableRow -table $stateTable -partitionKey $websiteName -rowKey $websiteName -property @{"CertificateHealthCheckFailures"=0;"StatusCode"=$currentState[0].StatusCode;"ErrorResponse"=$currentState[0].ErrorResponse} | Out-Null
    }
    elseif ($currentState.State -eq "Unhealthy") {
      Add-AzTableRow -table $stateTable -partitionKey $websiteName -rowKey $websiteName -property @{"CertificateHealthCheckFailures"=1;"StatusCode"=$currentState[0].StatusCode;"ErrorResponse"=$currentState[0].ErrorResponse} | Out-Null
    }
  } -ThrottleLimit $parallelThreads

  SetMessage "Raise alert if any certificate unhealthy deployment found"

  $unhealthyDeploymentsArray = @()
  $unhealthyDeploymentsArrayComplete = Get-AzTableRow -table $stateTable -customFilter $unhealthyQuery

  SetMessage "The number of certificate unhealthy deployments before whitelisting: $($unhealthyDeploymentsArrayComplete.Count)"

  $whitelistedDeploymentsArray = $whitelistedDeployments.Split(",")
  $unhealthyDeploymentsArray = $unhealthyDeploymentsArrayComplete | Where-Object { $whitelistedDeploymentsArray -notcontains $_.PartitionKey }

  $DeploymentsRed = @("Red deployments (Failure):")
  $DeploymentsYellow = @("Yellow deployments (Greater than 15s):")

  $DeploymentsRed += $unhealthyDeploymentsArray | Where-Object {$_.StatusCode -eq "2"} | ForEach-Object {"$($_.PartitionKey): $($_.ErrorResponse)"}
  $DeploymentsYellow += $unhealthyDeploymentsArray | Where-Object {$_.StatusCode -eq "1"} | ForEach-Object {"$($_.PartitionKey): $($_.ErrorResponse)"} 

  SetMessage "The number of certificate unhealthy deployments after whitelisting: $($unhealthyDeploymentsArray.Count)"

  if($unhealthyDeploymentsArray.Count -gt 0) {

    SendList -DeploymentsRed $DeploymentsRed -DeploymentsYellow $DeploymentsYellow -uri $sendEmailUri
  }
}

$ErrorActionPreference = 'Continue'

$disableCheck = [System.Convert]::ToBoolean($env:IpDisableRules)

if (-not $disableCheck) {
  SetMessage "Checking for health of all valid deployments"

  CheckHealth
}