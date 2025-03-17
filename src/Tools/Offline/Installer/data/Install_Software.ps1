$Logfile = "$PSScriptRoot\$(gc env:computername)_mct.log"
function log {
    [cmdletbinding()]
    Param(
    [parameter(Mandatory=$true,ValueFromPipeline)]
    [string]$logstring
    )
    $datetime = (Get-Date -format "dd-MMM-yyyy HH:mm")
    $logstring = $datetime + " : " + $logstring
    Add-content $Logfile -value $logstring
}

log "Installing Microsoft Community Training.."

function SanityCheck{
    #$SystemInfo = Get-ComputerInfo
    #if(-not $SystemInfo.HyperVisorPresent){        
    #    log "Hyper v is not installed"
    #    Write-Host ("Hyper v is not installed")
	#	exit
    #}
	PortCheck 443
    PortCheck 5001
    PortCheck 9995
}

function PortCheck{
    [cmdletbinding()]
    Param(
    [parameter(Mandatory=$true,ValueFromPipeline)]
    [uint16]$port
    )
    try
    {
    	$process = Get-Process -Id (Get-NetTCPConnection -LocalPort $port -ErrorAction Stop).OwningProcess -ErrorAction Stop
		Write-Host ("")
        Write-Host ("Port " + $port+ " is occupied. Please kill the below process")
        Write-Host ("Process Id : "+ $process.Id)
        Write-Host ("Process Name : "+ $process.ProcessName)
        log ("Port " + $port+ " is occupied. Please kill the below process")
        log ("Process Id : "+ $process.Id)
        log ("Process Name : "+ $process.ProcessName)
        exit
    }
    Catch
    {
		log $_.Exception.Message
    }
}

function InstallDockerImages{
    Write-Host ("")
    Write-Host ("Please wait.. Removing existing containers")
	log "Removing existing docker container"
    docker stop $(docker ps --format "{{.Names}}"|findstr "mct") 2>&1 | Out-Null
	docker rm $(docker ps -a --format "{{.Names}}"|findstr "mct") 2>&1 | Out-Null
	
	Write-Host ("")
    Write-Host ("Please wait.. Removing image data.")
	log "Removing existing docker images"
	docker rmi $(docker images --format "{{.Repository}}:{{.Tag}}"|findstr "mct") 2>&1| Out-Null

    Write-Host ("")
    Write-Host ("Please wait.. Loading image data. This will take several minutes.")
    Write-Host ("")
	log "Loading docker images from tar file"
	docker load -i $PSScriptRoot\mct.iis.tar
	docker load -i $PSScriptRoot\mct.db.tar
	docker load -i $PSScriptRoot\mct.blob.tar
}

function RunDockerContainer{
    Write-Host ("")
    Write-Host ("Starting docker containers")
    Write-Host ("")
	log "Starting docker containers"
	docker run -d --entrypoint powershell -it --name mct.db --restart=unless-stopped mct.db:3.0
	docker run -d --name mct.blob --restart=unless-stopped mct.blob:1.0
	docker run -d --entrypoint powershell -it -p 443:443 -p 5001:5001 -p 9995:9995 --name mct.iis --restart=unless-stopped mct.iis:3.0
    Write-Host ("")
    Write-Host ("Waiting before pinging portal")
}


function PingPortal{
timeout /t 30
if (-not("dummy" -as [type])) {
add-type -TypeDefinition @"
using System;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

public static class Dummy {
    public static bool ReturnTrue(object sender,
        X509Certificate certificate,
        X509Chain chain,
        SslPolicyErrors sslPolicyErrors) { return true; }

    public static RemoteCertificateValidationCallback GetDelegate() {
        return new RemoteCertificateValidationCallback(Dummy.ReturnTrue);
    }
}
"@
}

    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = [dummy]::GetDelegate()
    Try 
    { 
        Write-Host ("")
        Write-Host ("We are almost there...")
        $Page = Invoke-RestMethod -Uri https://localhost -Method Get
	    log $Page
        Write-Host ("")
        Write-Host ("Done. Start hotspot and browse https://192.168.137.1")
    }
    Catch
    {
        log $_.Exception.Message
        Write-Host ("Whoops!! Something went wrong,.")
    }
}
 
SanityCheck
InstallDockerImages
RunDockerContainer
PingPortal	