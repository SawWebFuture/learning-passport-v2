@echo off
OPENFILES >NUL 2>&1
IF ERRORLEVEL 1 (
	ECHO This batch file requires elevated privilege, please run as Administrator
	pause
	EXIT /B 1
)
echo Setting Up Environment. This will take several minutes. Please restart once "Done".
echo.

Powershell.exe -executionpolicy Unrestricted -File %0\..\data\Setup_Environment.ps1

echo.
echo Done
echo.
pause

