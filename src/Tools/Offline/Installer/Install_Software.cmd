@echo off
OPENFILES >NUL 2>&1
IF ERRORLEVEL 1 (
	ECHO This batch file requires elevated privilege, please run as Administrator
	pause
	EXIT /B 1
)

set /A retry=1
set /A maxretry=5
:loop
docker ps
if errorlevel 1 (
	cls
	echo.
	ECHO %retry% : Docker is not running. Trying in 1 minute....
	timeout /t 60
	set /A retry+=1
	IF %retry% LSS %maxretry% goto :loop
	IF %retry% GEQ %maxretry% (
		ECHO Docker could not be started
		pause
		EXIT /B 1
	)
)
cls

setlocal
:PROMPT
SET /P AREYOUSURE=This is fresh installation and it will remove existing data. Are you sure (Y/[N])?
IF /I "%AREYOUSURE%" NEQ "Y" GOTO END

echo.

Powershell.exe -executionpolicy Unrestricted -File %0\..\data\Install_Software.ps1

echo.
pause

:END
endlocal
