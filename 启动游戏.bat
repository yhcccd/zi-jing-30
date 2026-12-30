@echo off
rem 《紫荆三十载》启动脚本：直接运行自包含exe，无需安装.NET/无需构建
rem 使用bat自身所在目录的绝对路径，bat被复制到任何位置都能找到游戏
setlocal
set "EXE=%~dp0publish\Hk30Game.exe"
if not exist "%EXE%" set "EXE=%~dp0src\bin\Debug\net8.0\Hk30Game.exe"
if not exist "%EXE%" set "EXE=C:\Users\HW\Desktop\youx\publish\Hk30Game.exe"
if not exist "%EXE%" (
    echo [错误] 找不到游戏exe，已尝试:
    echo   %~dp0publish\Hk30Game.exe
    echo   %~dp0src\bin\Debug\net8.0\Hk30Game.exe
    echo   C:\Users\HW\Desktop\youx\publish\Hk30Game.exe
    echo 请在项目目录执行: dotnet publish src -c Release -r win-x64 --self-contained true -o publish
    pause
    exit /b 1
)
title 紫荆三十载 · 庆祝香港回归祖国30周年
start /wait "" "%EXE%"
if errorlevel 1 (
    echo.
    echo [错误] 游戏异常退出，错误日志: %APPDATA%\Hk30Game\debug.log
    pause
)
endlocal
