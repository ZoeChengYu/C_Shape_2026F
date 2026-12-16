$bytes = [System.IO.File]::ReadAllBytes('C:\Users\ChengYu\Desktop\C#\0930\AboutMineMapGUI\AboutMineMapGUI\AboutMineMapGUI.dll')
$str = [System.Text.Encoding]::Unicode.GetString($bytes)
$matches = [System.Text.RegularExpressions.Regex]::Matches($str, "[\u0020-\u007E]{4,50}")
$matches | ForEach-Object { $_.Value } | Select-Object -Unique | Set-Content 'C:\Users\ChengYu\Desktop\C#\0930\unicode_strings.txt'
