# 📚 Index Dokumentasi - Sistem Pengajuan Surat Izin Siswa

## 🚀 Mulai Cepat

Baru pertama kali? Baca file ini:
1. **[README_QUICK_START.md](README_QUICK_START.md)** - Panduan cepat setup dan menjalankan aplikasi

## ❌ Troubleshooting

### Login Tidak Bisa (Password Salah)
**[README_LOGIN_PROBLEM.md](README_LOGIN_PROBLEM.md)** ⭐
- Password salah
- User tidak ditemukan
- Solusi: Jalankan `FixAllPasswords.bat`

### Dashboard Guru Kosong
**[README_DASHBOARD_KOSONG.md](README_DASHBOARD_KOSONG.md)** ⭐
- Login berhasil tapi dashboard kosong
- Data tidak muncul
- Solusi: Jalankan `AddGuruData.bat`

### Halaman Verifikasi Izin Error
**[README_FIX_VERIFIKASI.md](README_FIX_VERIFIKASI.md)** ⭐
- Halaman tidak bisa dibuka
- Error saat akses menu
- Solusi: Jalankan `RunDiagnostic.bat`

### Cara Menambah Akun
**[CARA_TAMBAH_AKUN.md](CARA_TAMBAH_AKUN.md)**
- Tambah akun admin, guru, siswa
- 3 metode: GUI, Script, Manual

---

## 🛠️ Script Helper

### Batch Files (Windows)
| Script | Fungsi | Kapan Digunakan |
|--------|--------|-----------------|
| **AddGuruData.bat** | Tambah data detail guru | Dashboard guru kosong ⭐ |
| **FixAllPasswords.bat** | Reset semua password | Login tidak bisa ⭐ |
| **RunSeedData.bat** | Tambah semua data akun | Setup awal / reset data |
| **RunDiagnostic.bat** | Diagnosa data guru | Verifikasi izin error |

### MongoDB Scripts
| Script | Fungsi |
|--------|--------|
| **AddGuruData.js** | Script tambah data guru |
| **FixAllPasswords.js** | Script reset password |
| **SeedMoreUsers.js** | Script seed semua data |
| **FixGuruData.js** | Script diagnosa guru |

---

## 📋 Panduan Berdasarkan Situasi

### Situasi 1: Baru Install Aplikasi
1. Jalankan: `RunSeedData.bat`
2. Login: admin / admin123 atau guru1 / guru123
3. Selesai!

### Situasi 2: Login Tidak Bisa
1. Jalankan: `FixAllPasswords.bat`
2. Login dengan password default:
   - Admin: admin / admin123
   - Guru: guru1 / guru123
   - Siswa: siswa1 / siswa123

### Situasi 3: Dashboard Guru Kosong
1. Jalankan: `AddGuruData.bat`
2. Logout dan login lagi
3. Dashboard harus menampilkan data

### Situasi 4: Verifikasi Izin Error
1. Jalankan: `RunDiagnostic.bat`
2. Ikuti instruksi yang muncul
3. Atau baca: README_FIX_VERIFIKASI.md

### Situasi 5: Ingin Menambah Akun Baru
1. Baca: CARA_TAMBAH_AKUN.md
2. Pilih metode (GUI/Script/Manual)
3. Ikuti langkah-langkah

---

## 🆘 Bantuan Cepat

**Q: Login tidak bisa / password salah?**  
A: Jalankan `FixAllPasswords.bat`

**Q: Dashboard guru kosong?**  
A: Jalankan `AddGuruData.bat` lalu logout dan login lagi ⭐

**Q: Halaman Verifikasi Izin error?**  
A: Jalankan `RunDiagnostic.bat`

**Q: Cara menambah akun baru?**  
A: Baca CARA_TAMBAH_AKUN.md

**Q: Lupa password?**  
A: Jalankan `FixAllPasswords.bat`

**Q: MongoDB tidak connect?**  
A: Cek service: `net start MongoDB`

---

## 📂 Struktur File Penting

```
📁 Project Root
├── 📄 INDEX_DOKUMENTASI.md (File ini)
├── 📄 README_QUICK_START.md (⭐ Mulai dari sini)
├── 📄 README_LOGIN_PROBLEM.md (Fix login)
├── 📄 README_DASHBOARD_KOSONG.md (Fix dashboard)
├── 📄 README_FIX_VERIFIKASI.md (Fix verifikasi)
├── 📄 CARA_TAMBAH_AKUN.md (Tambah akun)
├── 📄 AddGuruData.bat (Script fix dashboard)
├── 📄 FixAllPasswords.bat (Script fix password)
├── 📄 RunSeedData.bat (Script seed data)
└── 📄 RunDiagnostic.bat (Script diagnosa)
```

---

## ✅ Password Default

Setelah menjalankan `FixAllPasswords.bat` atau `RunSeedData.bat`:

| Role | Username | Password |
|------|----------|----------|
| Admin | admin | admin123 |
| Guru | guru1 | guru123 |
| Siswa | siswa1 | siswa123 |

---

**Tip:** Bookmark file ini untuk akses cepat! 🔖

**Terakhir diupdate:** 3 Januari 2026
