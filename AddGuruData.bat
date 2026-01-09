@echo off
echo ========================================
echo Menambahkan Data Detail Guru
echo ========================================
echo.

REM Check if mongosh is installed
where mongosh >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: mongosh tidak ditemukan!
    echo Pastikan MongoDB Shell sudah terinstall.
    echo.
    pause
    exit /b 1
)

echo Script ini akan menambahkan data detail untuk guru yang belum memiliki data.
echo.
set /p confirm="Lanjutkan? (Y/N): "
if /i not "%confirm%"=="Y" (
    echo Dibatalkan.
    pause
    exit /b 0
)

echo.
echo Menambahkan data guru...
echo.

mongosh mongodb://localhost:27017/PengajuanSuratIzin --quiet --file AddGuruData.js

echo.
echo ========================================
echo Selesai!
echo ========================================
echo.
echo Sekarang coba:
echo 1. Logout dari aplikasi
echo 2. Login lagi dengan guru1 / guru123
echo 3. Dashboard harus menampilkan data dengan benar
echo.
pause
