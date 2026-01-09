# Sistem Pengajuan Surat Izin Siswa

Aplikasi web untuk mengelola pengajuan izin siswa di sekolah.

## 🚀 Quick Start

### 1. Setup Database
```cmd
RunSeedData.bat
```

### 2. Jalankan Aplikasi
```cmd
dotnet run
```

### 3. Login
- **Admin:** admin / admin123
- **Guru:** guru1 / guru123
- **Siswa:** siswa1 / siswa123

Akses: `http://localhost:5000`

---

## ❌ Troubleshooting

| Masalah | Solusi |
|---------|--------|
| Login tidak bisa | Jalankan `FixAllPasswords.bat` |
| Dashboard guru kosong | Jalankan `AddGuruData.bat` |
| Verifikasi izin error | Jalankan `RunDiagnostic.bat` |

---

## 📚 Dokumentasi Lengkap

Baca **[INDEX_DOKUMENTASI.md](INDEX_DOKUMENTASI.md)** untuk panduan lengkap.

### File Penting:
- **README_QUICK_START.md** - Panduan setup lengkap
- **README_LOGIN_PROBLEM.md** - Fix masalah login
- **README_DASHBOARD_KOSONG.md** - Fix dashboard kosong
- **README_FIX_VERIFIKASI.md** - Fix error verifikasi
- **CARA_TAMBAH_AKUN.md** - Cara tambah akun

---

## 🎯 Fitur

### Siswa
- Ajukan izin (sakit, izin keluarga, dll)
- Upload bukti
- Lihat status izin
- Riwayat izin

### Guru
- Lihat izin siswa di kelasnya
- Setujui/Tolak izin
- Tambah catatan

### Admin
- Kelola data siswa & guru
- Kelola jenis izin
- Laporan dengan filter
- Export Excel & PDF

---

## 🛠️ Teknologi

- ASP.NET Core 9.0
- MongoDB
- Bootstrap 5
- jQuery

---

## 📞 Support

Jika ada masalah, baca dokumentasi di **INDEX_DOKUMENTASI.md** atau jalankan script helper yang sesuai.
