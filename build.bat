@echo off
setlocal
rem Build DisplayAwake.exe with the csc.exe bundled with .NET Framework 4.x.
rem Usage: build.bat        -> dist\DisplayAwake.exe
rem        build.bat test   -> also compile and run tests\L10nTest.cs

set "ROOT=%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo Could not find csc.exe ^(.NET Framework 4.x is required^).
    exit /b 1
)
if not exist "%ROOT%dist" mkdir "%ROOT%dist"

"%CSC%" /nologo /codepage:65001 /target:winexe /optimize+ /win32icon:"%ROOT%src\DisplayAwake.ico" /out:"%ROOT%dist\DisplayAwake.exe" /r:System.Windows.Forms.dll /r:System.Drawing.dll "%ROOT%src\DisplayAwake.cs"
if errorlevel 1 exit /b 1
echo Built: %ROOT%dist\DisplayAwake.exe

if /i "%~1"=="test" (
    "%CSC%" /nologo /codepage:65001 /target:exe /out:"%ROOT%dist\L10nTest.exe" /main:DisplayAwake.L10nTest /r:System.Windows.Forms.dll /r:System.Drawing.dll "%ROOT%src\DisplayAwake.cs" "%ROOT%tests\L10nTest.cs"
    if errorlevel 1 exit /b 1
    "%ROOT%dist\L10nTest.exe"
)
