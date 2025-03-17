param([string]$WithBrowser,[string]$BaseUrl)

write-output ">>>>>>>> Building Test Project With Selected Browser >>>>>>>>>>"

$Global:SelectedBrowser = $WithBrowser
$Global:SelectedBaseUrl = $BaseUrl

$vsTestBuild = "$Env:SystemDrive\Program Files (x86)\Microsoft Visual Studio 14.0\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
$appConfig = "..\..\FrontEnd\WebSites\LearnerWebSite\AutomationTestCases\App.config"
#Replace app.config file with selected browser
$doc = (Get-Content $appConfig) -as [Xml]
$browser = $doc.configuration.appSettings.add | where {$_.Key -eq 'BrowserName'}
$browser.value = $SelectedBrowser.ToUpper()
$url = $doc.configuration.appSettings.add | where {$_.Key -eq 'BaseURL'}
$url.value = $SelectedBaseUrl
$doc.Save($appConfig)

