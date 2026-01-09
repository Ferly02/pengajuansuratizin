@echo off
echo ========================================
echo Menambahkan Data Akun ke MongoDB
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

echo PERINGATAN: Script ini akan menambahkan data berikut:
echo - 2 Admin (admin, admin2)
echo - 4 Guru (guru1-4)
echo - 10 Siswa (siswa1-10)
echo.
echo Jika data sudah ada, akan terjadi error duplicate key.
echo.
set /p confirm="Lanjutkan? (Y/N): "
if /i not "%confirm%"=="Y" (
    echo Dibatalkan.
    pause
    exit /b 0
)

echo.
echo Menjalankan script seed data...
echo.

mongosh mongodb://localhost:27017/PengajuanSuratIzin --quiet --file SeedMoreUsers.js

echo.
echo ========================================
echo Seed data selesai!
echo ========================================
echo.
echo Akun yang berhasil ditambahkan:
echo - Admin: admin/admin123, admin2/admin123
echo - Guru: guru1-4/guru123
echo - Siswa: siswa1-10/siswa123
echo.
echo Jalankan RunDiagnostic.bat untuk verifikasi data.
echo.
pause
