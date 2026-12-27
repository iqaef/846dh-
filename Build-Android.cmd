@echo off
setlocal
cd /d "%~dp0"
if not defined UNITY_EDITOR set "UNITY_EDITOR=D:\Unity\6000.0.85f2\Editor\Unity.exe"
if not exist "%UNITY_EDITOR%" (
  echo Set UNITY_EDITOR to the path to Unity.exe
  pause
  exit /b 1
)
if not exist Builds mkdir Builds
"%UNITY_EDITOR%" -batchmode -quit -buildTarget Android -projectPath "%CD%" -executeMethod Entermon.AndroidPackage.Build -logFile "%CD%\Builds\Android.log"
if errorlevel 1 goto failed
if not exist Builds\ENTERMON.apk goto failed
echo Built Builds\ENTERMON.apk
pause
exit /b 0
:failed
echo Build failed. See Builds\Android.log and check Unity Hub license.
pause
exit /b 1
