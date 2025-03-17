param([string]$WithTestCases)

$vsTestBuild = "$Env:SystemDrive\Program Files (x86)\Microsoft Visual Studio 14.0\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"

& $vsTestBuild "..\..\..\out\debug-i386-unittest\AutomationTestCases\AutomationTestCases.dll" /Tests:$WithTestCases
