@echo off
rem AnodE WhisperX installer: double-click this file.
chcp 65001 >nul
cd /d "%~dp0"
powershell -NoProfile -Command "Get-ChildItem -Recurse | Unblock-File" >nul 2>&1
"%~dp0anode-whisperx-setup.exe" install %*
if errorlevel 1 pause
