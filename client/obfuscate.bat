@echo off
rem Obfuscate the freshly built RzCore.exe with ConfuserEx (free, https://github.com/mkaring/ConfuserEx).
rem Requires client\tools\ConfuserEx\Confuser.CLI.exe (project file: RzCore.crproj).
setlocal
cd /d "%~dp0"

set "CFX=tools\ConfuserEx\Confuser.CLI.exe"
if not exist "%CFX%" goto nocfx
if not exist "RzCore.exe" goto noexe

echo Obfuscation de RzCore.exe avec ConfuserEx...
"%CFX%" -n RzCore.crproj
if errorlevel 1 goto cfxfail
if not exist "obf\RzCore.exe" goto noout

copy /y "obf\RzCore.exe" "RzCore.exe" >nul
if exist "..\server\public" copy /y "RzCore.exe" "..\server\public\RzCore.exe" >nul
echo.
echo RzCore.exe obfusque et pret.
goto end

:nocfx
echo [!] ConfuserEx introuvable : %CFX%
echo     Telecharge ConfuserEx-CLI.zip sur https://github.com/mkaring/ConfuserEx/releases
echo     et decompresse-le dans client\tools\ConfuserEx : on doit y voir Confuser.CLI.exe
goto end

:noexe
echo [!] RzCore.exe absent : lance d'abord build.bat.
goto end

:cfxfail
echo [!] ConfuserEx a echoue : RzCore.exe reste NON obfusque.
goto end

:noout
echo [!] ConfuserEx n'a pas produit obf\RzCore.exe
goto end

:end
endlocal
