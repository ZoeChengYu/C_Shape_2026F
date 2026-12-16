$bytes = [System.IO.File]::ReadAllBytes('C:\Users\ChengYu\Desktop\C#\0930\AboutMineMapGUI\AboutMineMapGUI\AboutMineMapGUI.dll')
$str = [System.Text.Encoding]::ASCII.GetString($bytes)
$matches = [System.Text.RegularExpressions.Regex]::Matches($str, '[a-zA-Z0-9_]{4,40}')
$list = @()
foreach ($m in $matches) {
    if ($m.Value -match 'btn|lbl|show|pic|panel|Click|Mine|Map|Bomb') {
        $list += $m.Value
    }
}
$list | Select-Object -Unique | Set-Content 'C:\Users\ChengYu\Desktop\C#\0930\tokens.txt'
