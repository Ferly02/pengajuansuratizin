# Cara Memperbaiki Masalah Login

## ❌ Masalah: Login Guru1 Tidak Bisa

### Penyebab Umum
1. **Password salah** - Ada konflik password antara seed awal (123456) dan seed tambahan (guru123)
2. **Data tidak lengkap** - User ada tapi data detail guru tidak ada
3. **Data tidak ada** - User guru1 belum dibuat di database

---

## 🔧 Solusi Cepat

### Solusi 1: Perbaiki Password (COBA INI DULU!)

Jalankan script ini untuk memperbaiki semua password:

```cmd
FixAllPasswords.bat
```

Script ini akan mengubah password ke default yang benar:
- Admin: `admin123`
- Guru: `guru123`
- Siswa: `siswa123`

Setelah itu, coba login dengan:
- Username: `guru1`
- Password: `guru123`

---

### Solusi 2: Cek Data Guru1

Jalankan script untuk mengecek data guru1:

```cmd
CheckGuru1.bat
```

Script ini akan menampilkan:
- ✓ Apakah user guru1 ada
- ✓ Apakah password benar
- ✓ Apakah data detail guru ada
- ✓ Apakah ada siswa di kelasnya

---

### Solusi 3: Reset Semua Data

Jika masih bermasalah, reset semua data dan seed ulang:

**Langkah 1: Hapus semua data**

Buka MongoDB Compass atau mongosh, jalankan:

```javascript
use PengajuanSuratIzin

db.Users.deleteMany({})
db.Gurus.deleteMany({})
db.Siswas.deleteMany({})
db.Izins.deleteMany({})
db.Notifikasis.deleteMany({})
```

**Langkah 2: Seed data baru**

```cmd
RunSeedData.bat
```

**Langkah 3: Test login**

- Username: `guru1`
- Password: `guru123`

---

## 🔍 Diagnosa Manual

### Cek di MongoDB Compass

1. **Buka MongoDB Compass**
2. **Connect ke:** `mongodb://localhost:27017`
3. **Pilih database:** `PengajuanSuratIzin`
4. **Buka collection:** `Users`
5. **Cari user guru1:**

```javascript
{ Username: "guru1" }
```

6. **Cek field:**
   - Username: harus `guru1`
   - Password: harus `guru123`
   - Role: harus `2` (Guru)
   - _id: copy ID ini

7. **Buka collection:** `Gurus`
8. **Cari data guru dengan UserId:**

```javascript
{ UserId: ObjectId("PASTE_ID_DARI_STEP_6") }
```

9. **Pastikan ada data dengan:**
   - NIP
   - MataPelajaran
   - WaliKelas
   - NoTelepon

---

## 📋 Checklist Troubleshooting

- [ ] MongoDB service berjalan (`net start MongoDB`)
- [ ] Database `PengajuanSuratIzin` ada
- [ ] User guru1 ada di collection `Users`
- [ ] Password guru1 adalah `guru123`
- [ ] Role guru1 adalah `2` (Guru)
- [ ] Data guru1 ada di collection `Gurus`
- [ ] Ada siswa di kelas yang menjadi WaliKelas guru1
- [ ] Aplikasi berjalan (`dotnet run`)
- [ ] Bisa akses halaman login

---

## 🎯 Password Default yang Benar

Setelah menjalankan `FixAllPasswords.bat` atau `RunSeedData.bat`:

### Admin
| Username | Password |
|----------|----------|
| admin | admin123 |
| admin2 | admin123 |

### Guru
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

---

## 🛠️ Script Helper

| Script | Fungsi |
|--------|--------|
| `FixAllPasswords.bat` | Perbaiki semua password ke default |
| `CheckGuru1.bat` | Cek data guru1 secara detail |
| `FixPasswordGuru.bat` | Perbaiki password guru saja |
| `RunDiagnostic.bat` | Diagnosa semua data guru |
| `RunSeedData.bat` | Tambah semua data dari awal |

---

## 💡 Tips

### Jika Login Berhasil Tapi Halaman Verifikasi Error

Baca: `README_FIX_VERIFIKASI.md`

### Jika Ingin Ganti Password

```javascript
// Di MongoDB Compass atau mongosh
use PengajuanSuratIzin

db.Users.updateOne(
  { Username: "guru1" },
  { $set: { Password: "PASSWORD_BARU" } }
)
```

### Jika Lupa Username

```javascript
// Lihat semua user guru
db.Users.find({ Role: 2 })
```

---

## 📞 Masih Bermasalah?

1. Jalankan `CheckGuru1.bat` dan screenshot hasilnya
2. Coba login dan screenshot error (jika ada)
3. Buka browser, tekan F12, screenshot Console
4. Kirim screenshot ke developer

---

## ✅ Verifikasi Setelah Perbaikan

1. Jalankan `CheckGuru1.bat` - harus semua ✓
2. Login dengan guru1 / guru123 - harus berhasil
3. Buka menu Dashboard - harus tampil
4. Buka menu Verifikasi Izin - harus tampil
5. Selesai! ✨

---

**Dibuat:** 3 Januari 2026
**Status:** Siap Digunakan
