@echo off
rem Build the Bingo WinForms project
pushd "%~dp0"
dotnet build "3.csproj" -c Debug
if errorlevel 1 (
    echo Build failed. Check the errors above.
    popd
    exit /b 1
)
rem Run the generated executable
start "Bingo" "bin\Debug\net10.0-windows\3.exe"
popd
