@echo off
setlocal
title Path to Heaven - Playtest Server
cd /d "%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0play.ps1"
if errorlevel 1 (
  echo.
  echo Could not start the game server. See the message above.
  pause
)
