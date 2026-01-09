# Quick Start Guide - Sistem Izin Siswa

## 🚀 Menjalankan Aplikasi

### 1. Pastikan MongoDB Berjalan
```cmd
# Cek status MongoDB
net start MongoDB

# Jika belum berjalan, start MongoDB
net start MongoDB
```

### 2. Jalankan Aplikasi
```cmd
dotnet run
```

Aplikasi akan berjalan di: `http://0.0.0.0:5000`

Akses dari:
- Komputer lokal: `http://localhost:5000`
- Komputer lain di jaringan: `http://[IP_KOMPUTER]:5000`

## 📝 Setup Data Awal

### Opsi 1: Menggunakan Batch File (Termudah)
Double-click file `RunSeedData.bat` atau jalankan:
```cmd
RunSeedData.bat
```

### Opsi 2: Manual dengan mongosh
```cmd
mongosh mongodb://localhost:27017/PengajuanSuratIzin --file SeedMoreUsers.js
```

### Opsi 3: MongoDB Compass
1. Buka MongoDB Compass
2. Connect ke `mongodb://localhost:27017`
3. Pilih database `PengajuanSuratIzin`
4. Klik tab "mongosh"
5. Copy-paste isi file `SeedMoreUsers.js`
6. Tekan Enter

## 🔐 Akun Login Default

### Admin
| Username | Password | Akses |
|----------|----------|-------|
| admin | admin123 | Kelola semua data, laporan |
| admin2 | admin123 | Kelola semua data, laporan |

### Guru (Wali Kelas)
| Username | Password | Wali Kelas |
|----------|----------|------------|
| guru1 | guru123 | XII IPA 1 |
| guru2 | guru123 | XII IPA 2 |
| guru3 | guru123 | XII IPS 1 |
| guru4 | guru123 | XII IPS 2 |

### Siswa
| Username | Password | Kelas |
|----------|----------|-------|
| siswa1 | siswa123 | XII IPA 1 |
| siswa2 | siswa123 | XII IPA 1 |
| siswa3 | siswa123 | XII IPA 2 |
| siswa4 | siswa123 | XII IPA 2 |
| siswa5 | siswa123 | XII IPS 1 |
| siswa6 | siswa123 | XII IPS 1 |
| siswa7 | siswa123 | XII IPS 2 |
| siswa8 | siswa123 | XII IPS 2 |
| siswa9 | siswa123 | XII IPA 1 |
| siswa10 | siswa123 | XII IPA 2 |

## 🎯 Fitur per Role

### Siswa
- ✅ Ajukan izin (sakit, izin keluarga, dll)
- ✅ Upload bukti (foto/dokumen)
- ✅ Lihat status izin (Menunggu/Disetujui/Ditolak)
- ✅ Lihat riwayat izin
- ✅ Terima notifikasi

### Guru (Wali Kelas)
- ✅ Lihat daftar izin siswa di kelasnya
- ✅ Setujui/Tolak izin
- ✅ Tambah catatan/alasan
- ✅ Lihat detail izin dan bukti

### Admin
- ✅ Kelola data siswa
- ✅ Kelola data guru
- ✅ Kelola jenis izin
- ✅ Lihat semua izin
- ✅ Laporan dengan filter
- ✅ Export ke Excel
- ✅ Export ke PDF
- ✅ Print laporan

## 🔧 Troubleshooting

### Masalah: Halaman Verifikasi Izin Tidak Bisa Dibuka

**Solusi Cepat:**
```cmd
RunDiagnostic.bat
```

Script ini akan mengecek:
- Apakah setiap guru memiliki data lengkap
- Apakah WaliKelas sesuai dengan kelas siswa
- Memberikan instruksi perbaikan

**Baca panduan lengkap:** `README_FIX_VERIFIKASI.md`

### Masalah: MongoDB Connection Error

1. Cek MongoDB service:
```cmd
net start MongoDB
```

2. Cek connection string di `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017"
  },
  "MongoDbSettings": {
    "DatabaseName": "PengajuanSuratIzin"
  }
}
```

### Masalah: Port 5000 Sudah Digunakan

Edit `Properties/launchSettings.json`, ganti port:
```json
{
  "applicationUrl": "http://0.0.0.0:5001"
}
```

## 📚 Dokumentasi Lengkap

| File | Deskripsi |
|------|-----------|
| `README_SISTEM_IZIN.md` | Dokumentasi lengkap sistem izin |
| `README_MONGODB.md` | Dokumentasi MongoDB dan struktur data |
| `CARA_TAMBAH_AKUN.md` | Cara menambah akun manual |
| `README_FIX_VERIFIKASI.md` | Cara memperbaiki error verifikasi |
| `TROUBLESHOOTING_VERIFIKASI.md` | Troubleshooting lengkap |

## 🛠️ Script Helper

| File | Fungsi |
|------|--------|
| `RunSeedData.bat` | Tambah data akun otomatis |
| `RunDiagnostic.bat` | Diagnosa data guru |
| `SeedMoreUsers.js` | Script seed data MongoDB |
| `FixGuruData.js` | Script diagnosa MongoDB |

## 📞 Support

Jika masih ada masalah:
1. Cek log error di browser (F12 → Console)
2. Cek log error di terminal aplikasi
3. Baca file troubleshooting yang relevan
4. Screenshot error dan hubungi developer

## ✅ Checklist Setup

- [ ] MongoDB terinstall dan berjalan
- [ ] .NET SDK 9.0 terinstall
- [ ] Database `PengajuanSuratIzin` dibuat
- [ ] Data seed berhasil dijalankan
- [ ] Aplikasi berjalan dengan `dotnet run`
- [ ] Bisa login dengan akun default
- [ ] Semua fitur berfungsi normal

---

**Selamat menggunakan Sistem Izin Siswa!** 🎉
