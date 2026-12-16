@echo off
setlocal EnableExtensions
cd /d "%~dp0"
echo OffNet 1.7.8 - optional regression checks
set "CSC="
if exist "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not defined CSC if exist "%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not defined CSC for /f "delims=" %%I in ('where csc.exe 2^>nul') do if not defined CSC set "CSC=%%I"
if not defined CSC (
    echo [ERROR] csc.exe not found.
    exit /b 1
)
"%CSC%" /nologo /target:exe /main:OffNet.RegressionTests /platform:anycpu /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:Microsoft.CSharp.dll /out:OffNet.RegressionTests.exe OffNet.cs RegressionTests.cs
if errorlevel 1 exit /b 1
OffNet.RegressionTests.exe
set "RESULT=%ERRORLEVEL%"
del /q OffNet.RegressionTests.exe >nul 2>&1
exit /b %RESULT%
