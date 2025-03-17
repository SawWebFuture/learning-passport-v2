set %1
set %2
set %3

powershell -Command "& %cd%\ReplaceAppConfig.ps1 -WithBrowser '%Browser%' -BaseUrl '%BaseUrl%'" 

powershell -Command "& '%cd%\Build.ps1'" 

powershell -Command "& %cd%\RunTestCases.ps1 -WithTestCases '%TestCases%'" 
