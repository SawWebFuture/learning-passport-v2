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

  Function Get-ValidateParameter {
    Param(
      [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Variable
    )

    Process { $Variable }
  }

  Function Set-Message {
    Param( [Parameter(Mandatory = $true)][ValidateNotNullorEmpty()][string]$Message)
    Process { 
      Write-Output $Message
      Write-Debug $Message
    }
  }

  Function Reset-DAF {
    Param(
        [Parameter(Mandatory = $true)][string]$ResourceGroupName,
        [Parameter(Mandatory = $true)][string]$functionAppName,
        [Parameter(Mandatory = $true)][hashtable]$functionAppSettingsHashTable,
        [Parameter(Mandatory = $true)][string]$DAFUrl
    )

    # Updating function app back to deployment automation function
    Set-Message 'Updating function app back to deployment automation function ...'
    $functionAppSettingsHashTable['WEBSITE_RUN_FROM_PACKAGE'] = $DAFUrl
    $functionAppSettingsHashTable['AzureWebJobs.UpdateDeployment.Disabled'] = 'true'
    $functionAppSettingsHashTable['updateFlag'] = 'false'
    Set-AzWebApp -ResourceGroupName $ResourceGroupName -Name $functionAppName -AppSettings $functionAppSettingsHashTable
  }

  Function Set-Secret {
    Param(
        [Parameter(Mandatory = $true)][string]$keyVaultName,
        [Parameter(Mandatory = $true)][string]$Variable,
        [Parameter(Mandatory = $true)][SecureString]$SecretValue
    )

    Set-AzKeyVaultSecret -VaultName $keyVaultName -Name $Variable -SecretValue $SecretValue
  }

  Function Get-PhoneAuthCreds {
    Param(
      [Parameter(Mandatory = $true)][string]$webSiteName,
      [Parameter(Mandatory = $true)][AllowEmptyString()][string]$ADB2CCallbackURL
    )

    $PhoneAuthAPIUrl = 'https://phoneverification.azurefd.net/api/v1/Client'

    $ClientRedirectUris = @(('https://{0}.azurefd.net/signin-phone' -f $webSiteName), ('https://{0}.azurewebsites.net/signin-phone' -f $webSiteName), ('https://{0}-staging.azurewebsites.net/signin-phone' -f $webSiteName)) 
    
    if (![string]::IsNullOrWhiteSpace($ADB2CCallbackURL)) {
      Write-Host "ADB2CCallbackURL = $ADB2CCallbackURL"
      $ClientRedirectUris = $ClientRedirectUris + $ADB2CCallbackURL
    }
    
    $Phoneauthapiparams = @{ 
      ClientName         = $webSiteName
      ClientRedirectUris = $ClientRedirectUris
    }

    $PhoneauthapiBody = (ConvertTo-Json $Phoneauthapiparams)
    $PhoneAuthAPIResponse = Invoke-WebRequest $PhoneAuthAPIUrl -Method Post -Body $PhoneauthapiBody -UseBasicParsing -ContentType 'application/json'
    return $PhoneAuthAPIResponse
  }

  # Setting default action preferences
  $ErrorActionPreference = 'Stop'
  $DebugPreference = 'Continue'

  # Stopping and removing all background jobs
  Get-Job | Stop-Job | Remove-Job

  Set-Message -Message 'Starting setup for ADB2C Phone Auth Configuration ...'

  $MaxRunsForADB2CPhoneAuthScript = 3
  $DAFUrl = "https://sangamapps2.blob.core.windows.net/latest-sangam-production-package/DeploymentAutomationFunction.zip"

  Set-Message -Message 'Validating environment variables ...'
  $ResourceGroupName = Get-ValidateParameter -Variable $env:ResourceGroupName
  $storageAccountName = Get-ValidateParameter -Variable $env:storageAccountName
  $webSiteName = Get-ValidateParameter -Variable $env:websiteName
  $keyVaultName = Get-ValidateParameter -Variable $env:keyVaultName
  $deploymentId = Get-ValidateParameter -Variable $env:deploymentId
  $ADB2CCallbackURL = If ($env:ADB2CCallbackURL) { $env:ADB2CCallbackURL } else { '' }

  # Getting function app configuration settings
  Set-Message 'Getting function app configuration settings ...'
  $functionApp = (Get-AzResource -ResourceGroupName $ResourceGroupName -ResourceType "Microsoft.Web/sites" -ExpandProperties | Where-Object Kind -eq "functionapp")[0]
  $functionAppName = $functionApp.Name
  $functionAppSettingsList = (Get-AzWebApp -Name $functionAppName).SiteConfig.AppSettings
  $functionAppSettingsHashTable = @{}
  $functionAppSettingsList | ForEach-Object { $functionAppSettingsHashTable.Add($_.Name, $_.Value) }

  # Get storage account and context
  $storageAccount = Get-AzStorageAccount -ResourceGroupName $ResourceGroupName -Name $storageAccountName
  $storageAccountContext = $storageAccount.Context

  # Get storage table for retry state
  $scriptStatsTableName = 'DeploymentScriptsRuns'
  $scriptStatsTable = (Get-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName -ErrorAction SilentlyContinue).CloudTable
  if (!$scriptStatsTable) {
    $scriptStatsTable = (New-AzStorageTable -Context $storageAccountContext -Name $scriptStatsTableName).CloudTable
  }

  $statsPartitionKey = "ADB2CPhoneAuth"
  $statsRowKey = $deploymentId.ToString()

  # Validate number of retries
  $statsRow = Get-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey
  if (!$statsRow) {
    Add-AzTableRow -Table $scriptStatsTable -PartitionKey $statsPartitionKey -RowKey $statsRowKey -Property @{"Runs" = 1}
    Write-Output "Number of runs : 1"
  }
  else {
    Write-Output "Number of runs completed : $($statsRow.Runs)"
    if ($statsRow.Runs -ge $MaxRunsForADB2CPhoneAuthScript) {
      Set-Message 'Already done with maximum allowed script runs ...'
      Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
      Throw 'Exception! Already done with maximum allowed script runs.'
    }
    else {
      $statsRow.Runs = $statsRow.Runs + 1
      $statsRow | Update-AzTableRow -Table $scriptStatsTable
    }
  }

  # Generate Phone Authentication Credentials if doesnot exists
  If (!(Get-AzKeyVaultSecret -VaultName $keyVaultName -Name PhoneExternalAuthClientSecret)) {
    Write-Output 'Generating Phone authentication credentials ...'
    $PhoneAuthResponse = Get-PhoneAuthCreds -webSiteName $webSiteName -ADB2CCallbackURL $ADB2CCallbackURL
    If ($PhoneAuthResponse) {
      Write-Output 'Phone auth credentials generated successfully!'
      $PhoneExternalAuthClientId = (ConvertFrom-Json $PhoneAuthResponse.Content).ClientID | ConvertTo-SecureString -AsPlainText -Force
      $PhoneExternalAuthClientSecret = (ConvertFrom-Json $PhoneAuthResponse.Content).ClientSecret | ConvertTo-SecureString -AsPlainText -Force
    }
    Else {
      Set-Message 'Error while generating the Phone auth tokens. Please contact the Sangam support team.'
      Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl
      Throw 'Error while generating the Phone auth tokens. Please contact the Sangam support team.'
    }

    Set-Secret -keyVaultName $keyVaultName -Variable 'PhoneExternalAuthClientId' -SecretValue $PhoneExternalAuthClientId | Out-Null
    Set-Secret -keyVaultName $keyVaultName  -Variable 'PhoneExternalAuthClientSecret' -SecretValue $PhoneExternalAuthClientSecret | Out-Null      

    Set-Message "Added Phone authentication credentials in keyvault succesfully!"
  }
  Else{
    Set-Message "Phone authentication credentials already exists in keyvault."
  }

  # Updating the Phone auth clientId in appsetting
  $ADB2CPhoneExternalAuthClientId = Get-AzKeyVaultSecret -vaultName $keyVaultName -Name PhoneExternalAuthClientId -AsPlainText
  $functionAppSettingsHashTable['idp:ADB2CPhoneExternalAuthClientId'] =  If ($ADB2CPhoneExternalAuthClientId) { $ADB2CPhoneExternalAuthClientId.ToString() } else { '' }

  Set-Message "Phone authentication configuration completed successfully."

  # Reset deployment automation function
  Reset-DAF -ResourceGroupName $ResourceGroupName -functionAppName $functionAppName -functionAppSettingsHashTable $functionAppSettingsHashTable -DAFUrl $DAFUrl