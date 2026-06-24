@echo off
:: Menentukan direktori asli tempat run.exe dijalankan secara portable (mencari process parent di luar folder Temp)
for /f "delims=" %%i in ('powershell -NoProfile -Command "$curr = $pid; $res = ''; while ($curr -and $curr -ne 0) { $p = Get-CimInstance Win32_Process -Filter ('ProcessId = ' + $curr); if (-not $p) { break }; $val = $p.ExecutablePath; if ($val -and $val -notlike '*\powershell.exe' -and $val -notlike '*\cmd.exe' -and $val -notlike '*\wextract.exe' -and $val -notlike '*\explorer.exe' -and $val -notlike '*\Temp\*' -and $val -notlike 'C:\Windows\*') { $res = $val; break }; $curr = $p.ParentProcessId }; if ($res) { Split-Path -Parent $res } else { $pwd.Path }"') do set "LAUNCH_DIR=%%i"

if defined LAUNCH_DIR (
    cd /d "%LAUNCH_DIR%"
) else (
    cd /d "%~dp0"
)

echo ==========================================
echo Memulai Layanan Ngrok dan MeshCentral
echo ==========================================

:: 1. Menjalankan Ngrok di jendela CMD baru
echo Menjalankan Ngrok...
start "Ngrok Service" ngrok.exe http 443

:: 2. Memberikan jeda waktu agar Ngrok terhubung dan mendapatkan domain
echo Menunggu Ngrok untuk terhubung (5 detik)...
timeout /t 5 /nobreak >nul

:: 3. Menjalankan MeshCentral di jendela CMD utama
echo Menjalankan MeshCentral...
node node_modules/meshcentral

pause