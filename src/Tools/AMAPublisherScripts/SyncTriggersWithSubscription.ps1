Function Start-TaskFunctionApp {
  Param(
    [Parameter(Mandatory = $true)][string]$subscriptionId,
    [Parameter(Mandatory = $true)][string]$resourceGroupName
  )

  Get-AzSubscription -SubscriptionId $subscriptionId | Set-AzContext

  $functionApps = (Get-AzResource -ResourceGroupName $resourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object Kind -eq "functionapp")

  if (($functionApps.Name -match '-tfa-')) {
    $resourceName = ($functionApps.Name -match '-tfa-')[0]
    Invoke-AzResourceAction -ResourceGroupName $resourceGroupName -ResourceName $resourceName -ResourceType "Microsoft.Web/sites" -Action "syncfunctiontriggers" -Force

    $message = "Synced " + $resourceName + " in RG " + $resourceGroupName + " in Subscription " + $subscriptionId
    Write-Output $message
  }

}

Function Sync-TaskFunctionApp {
  Param(
    [Parameter(Mandatory = $true)][string[]]$subscriptionIds,
    [Parameter(Mandatory = $true)][string[]]$resourceGroupNames
  )
  
  for ($i = 0; $i -lt $subscriptionIds.length; $i++) {
      Start-TaskFunctionApp -SubscriptionId $subscriptionIds[$i] -ResourceGroupName $resourceGroupNames[$i]
  }
}