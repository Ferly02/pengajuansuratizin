@echo off
echo ========================================
echo Menjalankan Diagnosa Data Guru
echo ========================================
echo.

REM Check if mongosh is installed
where mongosh >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: mongosh tidak ditemukan!
    echo Pastikan MongoDB Shell sudah terinstall.
    echo Download dari: https://www.mongodb.com/try/download/shell
    echo.
    pause
    exit /b 1
)

echo Menjalankan script diagnosa...
echo.

mongosh mongodb://localhost:27017/PengajuanSuratIzin --quiet --file FixGuruData.js

echo.
echo ========================================
echo Diagnosa selesai!
echo ========================================
echo.
echo Jika ada masalah, baca file TROUBLESHOOTING_VERIFIKASI.md
echo.
pause
