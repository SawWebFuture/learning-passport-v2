# username password can be found in demoenv.PublishSettings
$username = '$mctoffline-demoenv'
$password = "****"
$website = "mctoffline-demoenv"

# Note that the $username here should look like `SomeUserName`, and **not** `SomeSite\SomeUserName`
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes(("{0}:{1}" -f $username, $password)))
$userAgent = "powershell/1.0"

# Upload the file
$zipDeployUrl = "https://$website.scm.azurewebsites.net/api/zipdeploy"
$zipFilePath = "App_Data.zip"
$Headers = @{
    'Authorization' = ('Basic {0}' -f $base64AuthInfo)
    'If-Match'      = '*'
}

Invoke-RestMethod -Uri $zipDeployUrl -TimeoutSec 900 -Headers $Headers -UserAgent $userAgent -Method POST -InFile $zipFilePath -ContentType "multipart/form-data"