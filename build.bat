@echo off
chcp 65001 >nul
title Build - Framex v2.0

set "ROOT=%~dp0"
set "CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "WPF=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

echo [1/2] Compilando Framex.exe...
taskkill /IM Framex.exe /F >nul 2>&1
"%CSC%" /nologo /t:winexe /optimize+ /codepage:65001 /win32icon:"%ROOT%app.ico" /win32manifest:"%ROOT%app.manifest" /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\WindowsBase.dll" /r:System.Xaml.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Management.dll /out:"%ROOT%Framex.exe" "%ROOT%GameBoosterPro.cs" "%ROOT%SystemEngine.cs" "%ROOT%ViewsExtra.cs"
if errorlevel 1 (
    echo [ERRO] Falha ao compilar Framex.exe.
    exit /b 1
)

echo [2/2] Compilando Framex_Setup.exe...
"%CSC%" /nologo /t:winexe /optimize+ /codepage:65001 /win32icon:"%ROOT%app.ico" /win32manifest:"%ROOT%app.manifest" /resource:"%ROOT%Framex.exe",Framex.exe /resource:"%ROOT%app.ico",app.ico /r:"%WPF%\PresentationFramework.dll" /r:"%WPF%\PresentationCore.dll" /r:"%WPF%\WindowsBase.dll" /r:System.Xaml.dll /out:"%ROOT%Framex_Setup.exe" "%ROOT%Setup.cs"
if errorlevel 1 (
    echo [ERRO] Falha ao compilar Framex_Setup.exe.
    exit /b 1
)

echo [OK] Framex.exe e Framex_Setup.exe gerados com sucesso!
exit /b 0
