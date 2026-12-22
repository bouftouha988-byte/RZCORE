@echo off
rem Local start. Secrets are NOT stored in this file anymore: copy config.example.bat to config.bat and fill it in.
cd /d "%~dp0server"
if exist "%~dp0config.bat" call "%~dp0config.bat"
if "%DISCORD_CLIENT_SECRET%"=="8Au1tx072BvTAR4DMrjl1E3I8mdClgMI" (
  echo.
  echo [!] DISCORD_CLIENT_SECRET is missing. Copy config.example.bat to config.bat and fill it in.
  echo.
  pause
  exit /b 1
)
node server.js
pause
