# username password can be found in devsangam.PublishSettings
$username = '$devsangam'
$password = "**"
$website = "devsangam"

# Note that the $username here should look like `SomeUserName`, and **not** `SomeSite\SomeUserName`
$base64AuthInfo = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes(("{0}:{1}" -f $username, $password)))
$userAgent = "powershell/1.0"

# Download the Web.config file
$fileName = "Web.config"
$remoteFilePath = "https://$website.scm.azurewebsites.net/api/vfs/site/wwwroot"
$remoteFileUrl = "$remoteFilePath/$fileName"
$localFilePath = "$fileName"
$Headers = @{
    'Authorization' = ('Basic {0}' -f $base64AuthInfo)
    'If-Match'      = '*'
}
Invoke-RestMethod -Uri $remoteFileUrl -OutFile $localFilePath -Headers $Headers -UserAgent $userAgent -Method GET 

# Replace the config
$customErrorHtml = '<customErrors mode="RemoteOnly" defaultRedirect="Error.html" />'
$customErrorOff = '<customErrors mode="Off" />'
(Get-Content $localFilePath) -replace $customErrorHtml, $customErrorOff | Set-Content $localFilePath

# Upload the file
Invoke-RestMethod -Uri $remoteFileUrl -Headers $Headers -UserAgent $userAgent -Method PUT -InFile $localFilePath -ContentType "multipart/form-data"