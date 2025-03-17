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

log "Starting env setup.."

function SanityCheck{
    # check if ip 192.168.137.1 is avaiable
    $ScopeAddress = Get-ItemProperty -Path HKLM:\SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters
    log ("ScopeAddress : "+$ScopeAddress.ScopeAddress)
    $ipaddresses = Get-NetIPAddress

    #Printing all existing network connections
    foreach ($ipaddress in $ipaddresses)
    {
        log ("IPAddress : "+$ipaddress.IPAddress)
        log ("InterfaceAlias : "+$ipaddress.InterfaceAlias)
    }

    if ($ipaddresses.IPAddress.Contains("192.168.137.1"))
    {
		log "IP address is already taken"
		Write-Host ("IP address is already taken")
		exit
    }
    #Check whether hardware virtualization is enabled
    $SystemInfo = Get-ComputerInfo
    log ("OsName : "+$SystemInfo.OsName)
    log ("OsVersion : "+$SystemInfo.OsVersion)
    log ("WindowsBuildLabEx : "+$SystemInfo.WindowsBuildLabEx)
    log ("System type : "+$SystemInfo.CsSystemFamily)
    log ("RAM : "+$SystemInfo.CsTotalPhysicalMemory)
    
    log ("HyperVisorPresent : "+$SystemInfo.HyperVisorPresent)
    log ("HyperVRequirementSecondLevelAddressTranslation : "+$SystemInfo.HyperVRequirementSecondLevelAddressTranslation)
    log ("HyperVRequirementVirtualizationFirmwareEnabled : "+$SystemInfo.HyperVRequirementVirtualizationFirmwareEnabled)

    if(-not $SystemInfo.HyperVisorPresent){
        if(-not $SystemInfo.HyperVRequirementVirtualizationFirmwareEnabled){
            log "Virtualization Firmware NOT Enabled"
		    Write-Host ("Virtualization Firmware NOT Enabled")
		    exit
        }
    }
}

function AddFirewallRule{
    $rules = Get-NetFirewallRule

    if (-not $rules.DisplayName.Contains("MCT_443"))
    {
        log "MCT_443 rule does not exist.. creating the rule"
        $rule = New-NetFirewallRule -DisplayName "MCT_443" -Direction Inbound -LocalPort 443 -Protocol TCP -Action Allow
    }
    else
    {
        log "MCT_443 rule exists"
    }

    if (-not $rules.DisplayName.Contains("MCT_5001"))
    {
        log "MCT_5001 rule does not exist.. creating the rule"
        $rule = New-NetFirewallRule -DisplayName "MCT_5001" -Direction Inbound -LocalPort 5001 -Protocol TCP -Action Allow
    }
    else
    {
        log "MCT_5001 rule exists"
    }

    if (-not $rules.DisplayName.Contains("MCT_9995"))
    {
        log "MCT_9995 rule does not exist.. creating the rule"
        $rule = New-NetFirewallRule -DisplayName "MCT_9995" -Direction Inbound -LocalPort 9995 -Protocol TCP -Action Allow
    }
    else
    {
        log "MCT_9995 rule exists"
    }
}


function InstallDocker{
    try{
	    Stop-Service -Name "docker" -Force -ErrorAction Stop | Out-Null
    }
    Catch
    {
        log $_.Exception.Message
    }
    log "Expanding docker engine archive.."
    Expand-Archive $PSScriptRoot\docker-19-03-5.zip -DestinationPath $Env:ProgramFiles -Force
    log "Expanding archive done.."

    log "Adding docker to env path.."
    $env:path += ";$env:ProgramFiles\docker"
    $newPath = "$env:ProgramFiles\docker;" + [Environment]::GetEnvironmentVariable("PATH",[EnvironmentVariableTarget]::Machine)
    [Environment]::SetEnvironmentVariable("PATH", $newPath,[EnvironmentVariableTarget]::Machine)
    log "Added docker to env path."
    log "Registering docker as a service"
    dockerd --register-service
    Set-Service -Name docker -StartupType Automatic
    log "Registered docker as a service"
}

function InstallConnectify{
    $CMD = $PSScriptRoot+"\Connectify2019Installer.exe"
    $ConfigPath = "/CONFIG="+$PSScriptRoot+"\config"
    $Args1 = "/EXPRESS"
    $Args2 = "/NONINTERACTIVE"
    $Args3 = "/NOUI"
    $Args4 = "/ACCEPTPOLICY"
    & $CMD $ConfigPath $Args1 $Args2 $Args3 $Args4 | Out-Null
}

function EnableWindowsFeature{
    log "Enabling hyper v and container"
    Enable-WindowsOptionalFeature -Online -FeatureName Microsoft-Hyper-V -NoRestart -All
    Enable-WindowsOptionalFeature -Online -FeatureName containers -All
	Write-Host ("")
	Write-Host ("Will restart in few seconds..")
	timeout /t 30
	Restart-Computer -Force
    log "Hyper v and container are enabled"
 }
 
SanityCheck
AddFirewallRule
InstallConnectify
InstallDocker
EnableWindowsFeature	