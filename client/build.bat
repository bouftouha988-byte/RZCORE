@echo off
rem Build RzCore.exe then obfuscate it with ConfuserEx (see obfuscate.bat).
setlocal
cd /d "%~dp0"
set RES=
if exist logo.png set RES=/resource:logo.png,logo.png /resource:lt.png,lt.png /resource:lp.png,lp.png
set ICO=
if exist rzcore.ico set ICO=/win32icon:rzcore.ico
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /out:RzCore.exe /win32manifest:rzcore.manifest %ICO% %RES% /r:System.Windows.Forms.dll /r:System.Drawing.dll RzCore.cs
if not exist RzCore.exe goto buildfail

call obfuscate.bat
goto done

:buildfail
echo [!] La compilation a echoue : RzCore.exe non produit.

:done
endlocal
pause
