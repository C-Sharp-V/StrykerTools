@echo off

setlocal

cd /d "%~dp0"

set PROJECTNAME=StrykerTools
set PACKAGEID=C-Sharp-V.%PROJECTNAME%
set OUTPUTDIR=nuget

if exist "%OUTPUTDIR%\%PACKAGEID%.*.nupkg" del "%OUTPUTDIR%\%PACKAGEID%.*.nupkg"

dotnet pack "%PROJECTNAME%\%PROJECTNAME%.csproj" -c Release -p:Platform=x64 -o "%OUTPUTDIR%"
if errorlevel 1 goto error_pack

dir /b "%OUTPUTDIR%\%PACKAGEID%.*.nupkg"
goto end

:error_pack
echo ERROR: Packing failed.
goto end

:end
