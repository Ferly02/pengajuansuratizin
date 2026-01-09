@echo off
echo ========================================
echo Memperbaiki Semua Password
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

echo Script ini akan mengubah password ke default:
echo   - Admin: admin123
echo   - Guru: guru123
echo   - Siswa: siswa123
echo.
set /p confirm="Lanjutkan? (Y/N): "
if /i not "%confirm%"=="Y" (
    echo Dibatalkan.
    pause
    exit /b 0
)

echo.
echo Mengupdate password...
echo.

mongosh mongodb://localhost:27017/PengajuanSuratIzin --quiet --file FixAllPasswords.js

echo.
echo ========================================
echo Selesai!
echo ========================================
echo.
echo Sekarang coba login dengan:
echo   Admin: admin / admin123
echo   Guru: guru1 / guru123
echo   Siswa: siswa1 / siswa123
echo.
pause
