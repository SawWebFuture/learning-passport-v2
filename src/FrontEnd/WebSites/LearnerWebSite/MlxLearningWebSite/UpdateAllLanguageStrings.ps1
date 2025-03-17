Write-Output "Replacing all language files with the latest files..."

$date = (get-date (get-date).addDays(-1) -format yyyyMMdd)
$global:StringResourceDestinationPath = "..\LocResources"
$global:StringResourceSourcePath = "\\simpleloc\drops\Drops\ProjectSangam_2199\$date.2\BinDrops\Android"
$global:StringResourceSourceEndPath= "src\FrontEnd\WebSites\LearnerWebSite\LocResources\GenericResource.resx"
$global:Languages= @("ar","es","fi","fr","hi","lt","ms-rMY","pt","qps-ploc","sv","te","th","uk","vi","zh-rCN","zh-rTW","id","tl","km","ru","ja","uz","sr-Latn-ME","sr-Cyrl-ME","sr","my","ky")

#Copy Local Resources
try
{
	For ($i=0; $i -lt $Languages.Length; $i++)
	{
		$language =  $Languages[$i]	
		$LocSource = "$StringResourceSourcePath\$language\$StringResourceSourceEndPath"
   
		#Change destination file name as per the language code
		if($language -match "-rMY")
		{
		   $language = $language -replace '-rMY',''
		}
		
		if($language -match "-rCN")
		{
		   $language = $language -replace '-rCN','-CN'
		}
		
		if($language -match "-rTW")
		{
		   $language = $language -replace '-rTW','-TW'
		}


		$LocDestination = "$StringResourceDestinationPath\GenericResource.$language.resx"

		if(Test-Path -path $LocSource)
		{
    			Copy-Item -Path $LocSource  -Destination $LocDestination -Force
		}
		else
		{
			$LocSource = $LocSource -replace '.2','.1'
			if(Test-Path -path $LocSource)
			{
				Copy-Item -Path $LocSource  -Destination $LocDestination -Force
			}		
		}
	}
}
catch
{
	Write-Output "Exception occured while copying local resource files"
}

Write-Output "All resx files replaced with latest translations"