####  build database container image from latest bits #####
az acr login --name mctoffline

docker stop mct.db 2>&1| Out-Null
docker rm mct.db 2>&1| Out-Null
docker rmi mctoffline.azurecr.io/mct.db:latest 2>&1| Out-Null

#Create database container based on base database image
docker run -d --entrypoint powershell -it --name mct.db --restart=unless-stopped mctoffline.azurecr.io/mct.db:1.0

#populate database server name
$dbserveripaddress = docker inspect -f "{{ .NetworkSettings.Networks.nat.IPAddress }}" mct.db
$dbservername = "$dbserveripaddress\offlinesangamdb"

#publish dacpac file
$sqlPackagePath = "C:\Program Files\Microsoft SQL Server\150\DAC\bin\SqlPackage.exe"
$dapacfile = "MlxDatabase.dacpac"
if(!(Test-Path -Path $sqlPackagePath)) 
{ 
    Write-Host "SqlPackage.exe file does not exist in the location $SqlPackagePath. Please verify the path or download and install SQLPackage at the link: https://docs.microsoft.com/en-us/sql/tools/sqlpackage-download?view=sql-server-2017 " -ForegroundColor Red ; Break
}
& $sqlPackagePath /Action:Publish /SourceFile:$dapacfile /TargetDatabaseName:"offlinesangamdb" /TargetServerName:$dbservername /TargetPassword:"" /TargetUser:"" /Variables:AdminEmailAddress="" /Variables:MLXSqlServicePassword=""

#commit changes
docker stop mct.db
docker commit mct.db mctoffline.azurecr.io/mct.db:latest
