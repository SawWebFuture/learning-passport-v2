#Input bindings are passed in via param block.
param([hashtable] $QueueItem, $TriggerMetadata)
#Write out the queue message and insertion time to the information log.
Write-Host "PowerShell queue trigger function processed work item: $QueueItem"
Write-Host "Queue item insertion time: $($TriggerMetadata.InsertionTime)"
Function Add-StorageQueueMessage {
  Param(
    [Parameter(Mandatory = $true)][string]$Status,
    [Parameter(Mandatory = $true)][object]$storageQueue,
    [Parameter(Mandatory = $true)][object]$entity,
    [object]$deploymentId,
    [object]$PackageUrl
  )
  
  if([string]::IsNullOrWhiteSpace($deploymentId)){
    $deploymentId = [guid]::NewGuid().ToString();
  }

  $CustomMessage = @{   Id = "RefreshFunction_"+$deploymentId
    Status                 = $Status
    Entity                 = $entity
    PackageUrl             = $PackageUrl
  } | ConvertTo-Json
  
  #Create a new message using a constructor of the CloudQueueMessage class
  $queueMessage = New-Object -TypeName "Microsoft.Azure.Storage.Queue.CloudQueueMessage,$($storageQueue.CloudQueue.GetType().Assembly.FullName)" `
    -ArgumentList $CustomMessage
      
  
  #Add a new message to the queue
  $storageQueue.CloudQueue.AddMessageAsync($queueMessage)
}
$DeploymentDetails = [hashtable]$QueueItem 
$DeploymentId = $DeploymentDetails.ID
$PackageUrl = $DeploymentDetails.PackageUrl
$ErrorActionPreference = 'Stop'
$DebugPreference = 'Continue'
# Stopping and removing all background jobs
Get-Job | Stop-Job | Remove-Job
Write-Output 'Refreshing Microsoft Community Training deployment settings...'
$ResourceGroupName = $env:ResourceGroupName
$storageAccountContext = (Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $env:storageAccountName).Context
$storageQueueName = 'statusqueue'
$storageQueue = Get-AzStorageQueue -Name $storageQueueName -Context $storageAccountContext -ErrorAction SilentlyContinue
If (!$storageQueue) { $storageQueue = New-AzStorageQueue -Name $storageQueueName -Context $storageAccountContext }
If ([string]::IsNullOrWhiteSpace($DeploymentId) -or [string]::IsNullOrWhiteSpace($PackageUrl)) {
  Add-StorageQueueMessage -Status 'Failed' -storageQueue $storageQueue -deploymentId $deploymentId -entity 'RefreshFunction' -PackageUrl $PackageUrl
}
else {
  $function = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object { $_.Kind -eq "functionapp" -and $_.Name -notmatch '-tfa-' })[0]
  $functionAppName = $function.Name
  $functionAppSettings = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings
  $functionAppSettingsHashTable = @{ }
  $functionAppSettings | ForEach-Object { $functionAppSettingsHashTable.Add($_.Name, $_.value) }
  $functionAppSettings
  #Setting the AzureWebJobs.UpdateDeployment.Disabled app setting to false.
  $functionAppSettingsHashTable['deploymentId'] = $DeploymentId.ToString()
  $functionAppSettingsHashTable['WEBSITE_RUN_FROM_PACKAGE'] = $PackageUrl
  $functionAppSettingsHashTable['AzureWebJobs.UpdateDeployment.Disabled'] = 'false'
  $functionAppSettingsHashTable['updateFlag'] = 'true'
  Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
  Add-StorageQueueMessage -Status 'Success' -storageQueue $storageQueue -deploymentId $DeploymentId -entity 'RefreshFunction' -PackageUrl $PackageUrl
}