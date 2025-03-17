#Gets all the resx files from LocResources folder where name starts from Generic
# Please run LocalizationRestore.cmd & LocalizationBuild.cmd in the project root directory(outside src directory) if the latest translations are not present inside LocResources directory
Get-ChildItem "..\..\..\LocResources\" -Filter Generic*.resx | 

#Iterate over all the resx files and output a corresponding json file
Foreach-Object { 
    $LocalizedStrings= @{};
    [xml]$xml = Get-Content $_.FullName -Encoding UTF8;

    $data = $xml.SelectNodes('//data')
    foreach($item in $data) {
        $LocalizedStrings.add($item.name, $item.value)
    }
    
    #Writes to a json file with same base name as the resx file
    $LocalizedStrings | ConvertTo-Json | Out-File ".\localizedFiles\resource\$($_.BaseName).json" -Encoding UTF8
}