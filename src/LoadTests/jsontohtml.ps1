param ([Parameter(Mandatory)] $inputFile, [Parameter(Mandatory)] $outputFile)

$newline = [Environment]::NewLine
$json = Get-Content $inputFile | Out-String | ConvertFrom-Json
$output = '<style>
    body {
        background-color: white;
        font-family:      "Calibri";
    }

    table {
        border-width:     1px;
        border-style:     solid;
        border-color:     black;
        border-collapse:  collapse;
        width:            100%;
    }

    th {
        border-width:     1px;
        padding:          5px;
        border-style:     solid;
        border-color:     black;
        background-color: #98C6F3;
    }

    td {
        border-width:     1px;
        padding:          5px;
        border-style:     solid;
        border-color:     black;
        background-color: White;
    }

    tr {
        text-align:       left;
    }
</style>'
    $output += "<table>$newline"
    $count = 1
    ForEach($field in $json.PsObject.Properties){
        $value = $field.Value
        $output += "<tr>$newline"
        if($count -eq 1){
            $output += "<th></th>"
            $value.psobject.Properties | ForEach-Object {
                $output += "<th>$($_.Name)</th>$newline"
            }
            $count = $count + 1
        }
         
        $output += "</tr>$newline"
        $output += "<tr>$newline"
        $output += "<td>$($field.Name)</td>"
        $value.psobject.Properties | ForEach-Object {
            $output += "<td>$($_.Value)</td>$newline"
          }
        $output += "</tr>$newline"
    }
    $output += "</table>$newline"

Set-Content -Path $outputFile -value $output