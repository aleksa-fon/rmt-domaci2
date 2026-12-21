@echo off
setlocal
cd /d "%~dp0"

set CONFIG=Debug
set SERVER=Server\bin\%CONFIG%\net10.0-windows\Server.exe
set CLIENT=Client\bin\%CONFIG%\net10.0-windows\Client.exe

if not exist "%SERVER%" goto build
if not exist "%CLIENT%" goto build
goto pocetak

:build
echo Projekat nije buildovan, pokrecem build...
dotnet build RMT_Domaci2.sln -c %CONFIG%
if errorlevel 1 (
    echo Build nije uspeo.
    pause
    exit /b 1
)

:pocetak
call :pokreniServer

:meni
echo.
echo ===== Beogradski maraton 2027 =====
echo  1 - Pokreni server (ako je ugasen)
echo  2 - Pokreni novog klijenta
echo  0 - Ugasi sve i izadji
set "izbor="
set /p "izbor=Izbor: "

if "%izbor%"=="1" (
    call :pokreniServer
    goto meni
)
if "%izbor%"=="2" (
    start "" "%CLIENT%"
    echo Pokrenut je novi klijent.
    goto meni
)
if "%izbor%"=="0" goto kraj

echo Nepostojeca opcija.
goto meni

:pokreniServer
tasklist /FI "IMAGENAME eq Server.exe" | find /I "Server.exe" >nul
if not errorlevel 1 (
    echo Server je vec pokrenut.
    exit /b
)
start "" "%SERVER%" --start
echo Server je pokrenut.
rem Kratka pauza da server pocne da slusa pre prvog klijenta
timeout /t 2 /nobreak >nul
exit /b

:kraj
echo Gasim klijente i server...
rem Prvo uredno zatvaranje (forme dobijaju FormClosing), pa nasilno za ono sto ostane
taskkill /IM Client.exe >nul 2>&1
taskkill /IM Server.exe >nul 2>&1
timeout /t 2 /nobreak >nul
taskkill /F /IM Client.exe >nul 2>&1
taskkill /F /IM Server.exe >nul 2>&1
endlocal
exit /b
