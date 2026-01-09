# Cara Memperbaiki Dashboard Guru Kosong

## ❌ Masalah
Login guru1 berhasil, tapi dashboard menampilkan data kosong:
- "Izin Menunggu Verifikasi" kosong
- "Wali Kelas" kosong

## 🔍 Penyebab
User guru1 ada di collection `Users`, tapi **data detail guru tidak ada** di collection `Gurus`.

Sistem memerlukan 2 data:
1. ✅ User di collection `Users` (untuk login) - **SUDAH ADA**
2. ❌ Data detail di collection `Gurus` (untuk dashboard & verifikasi) - **BELUM ADA**

---

## 🔧 Solusi Cepat (COBA INI!)

### Solusi 1: Tambah Data Guru Otomatis (Tercepat)

Jalankan script ini untuk menambahkan data detail guru:

```cmd
AddGuruData.bat
```

Script ini akan:
- Mengecek guru mana yang belum memiliki data detail
- Menambahkan data detail secara otomatis
- Menampilkan hasil

Setelah itu:
1. **Logout** dari aplikasi
2. **Login lagi** dengan guru1 / guru123
3. Dashboard harus menampilkan data dengan benar

---

### Solusi 2: Cek Data Dulu

Jalankan script untuk mengecek data guru1:

```cmd
CheckGuru1.bat
```

Script ini akan menampilkan:
- ✓ Apakah user guru1 ada
- ✓ Apakah data detail guru ada
- ✓ Apakah ada siswa di kelasnya
- Instruksi perbaikan jika ada masalah

---

### Solusi 3: Reset Semua Data

Jika masih bermasalah, reset semua data:

**Langkah 1: Hapus semua data**

Buka MongoDB Compass atau mongosh:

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

**Langkah 3: Test**

Login dengan guru1 / guru123

---

## 🔍 Diagnosa Manual di MongoDB Compass

### Langkah 1: Cek User Guru1

1. Buka MongoDB Compass
2. Connect ke `mongodb://localhost:27017`
3. Pilih database `PengajuanSuratIzin`
4. Buka collection `Users`
5. Filter: `{ Username: "guru1" }`
6. Harus ada 1 document dengan:
   - Username: `guru1`
   - Password: `guru123`
   - Role: `2` (Guru)
   - Copy `_id` (contoh: `677abc123def456789012345`)

### Langkah 2: Cek Data Detail Guru

1. Buka collection `Gurus`
2. Filter: `{ UserId: ObjectId("PASTE_ID_DARI_STEP_1") }`
3. Jika **TIDAK ADA** hasil → **INI MASALAHNYA!**
4. Jika **ADA** hasil → Cek field:
   - NIP
   - MataPelajaran
   - WaliKelas
   - NoTelepon

### Langkah 3: Tambah Data Manual (Jika Tidak Ada)

Jika data tidak ada, tambahkan manual:

1. Di collection `Gurus`, klik "Add Data" → "Insert Document"
2. Paste JSON ini (ganti USER_ID):

```json
{
  "UserId": {"$oid": "PASTE_USER_ID_DARI_STEP_1"},
  "NIP": "198501012010011001",
  "MataPelajaran": "Matematika",
  "WaliKelas": "XII IPA 1",
  "NoTelepon": "081234567890"
}
```

3. Klik "Insert"
4. Logout dan login lagi

---

## 📋 Struktur Data yang Benar

### Collection: Users
```json
{
  "_id": ObjectId("677abc123def456789012345"),
  "Username": "guru1",
  "Password": "guru123",
  "FullName": "Budi Santoso, S.Pd",
  "Email": "budi.santoso@sekolah.com",
  "Role": 2,
  "CreatedAt": ISODate("2026-01-03T00:00:00.000Z")
}
```

### Collection: Gurus
```json
{
  "_id": ObjectId("677xyz789abc012345678901"),
  "UserId": ObjectId("677abc123def456789012345"),
  "NIP": "198501012010011001",
  "MataPelajaran": "Matematika",
  "WaliKelas": "XII IPA 1",
  "NoTelepon": "081234567890"
}
```

**PENTING:** `UserId` di collection `Gurus` harus sama dengan `_id` di collection `Users`!

---

## ✅ Verifikasi Setelah Perbaikan

Dashboard guru harus menampilkan:
- ✅ Jumlah "Izin Menunggu Verifikasi" (angka, bisa 0 jika belum ada izin)
- ✅ "Wali Kelas" (contoh: XII IPA 1)
- ✅ Tombol "Lihat Pengajuan Izin" bisa diklik
- ✅ Menu "Verifikasi Izin" bisa dibuka

---

## 🛠️ Script Helper

| Script | Fungsi |
|--------|--------|
| `AddGuruData.bat` | Tambah data detail guru ⭐ COBA INI DULU! |
| `CheckGuru1.bat` | Cek data guru1 secara detail |
| `RunSeedData.bat` | Reset dan tambah semua data |
| `FixAllPasswords.bat` | Perbaiki password jika salah |

---

## 💡 Mengapa Ini Terjadi?

Ada 2 kemungkinan:

### 1. Seed Script Tidak Lengkap
- User guru1 dibuat manual atau dari seed awal
- Tapi data detail di collection `Gurus` tidak dibuat
- Solusi: Jalankan `AddGuruData.bat`

### 2. Data Terhapus
- Data detail guru pernah ada tapi terhapus
- User masih ada jadi masih bisa login
- Solusi: Jalankan `AddGuruData.bat`

---

## 📞 Masih Bermasalah?

1. Jalankan `CheckGuru1.bat` dan screenshot hasilnya
2. Buka MongoDB Compass, screenshot collection Users dan Gurus
3. Screenshot dashboard yang kosong
4. Kirim screenshot ke developer

---

## ✅ Checklist

- [ ] MongoDB service berjalan
- [ ] User guru1 ada di collection Users
- [ ] Password guru1 adalah guru123
- [ ] Role guru1 adalah 2 (Guru)
- [ ] Data guru1 ada di collection Gurus ⭐ **INI YANG PENTING!**
- [ ] UserId di Gurus sama dengan _id di Users
- [ ] Ada siswa di kelas XII IPA 1
- [ ] Logout dan login lagi setelah perbaikan
- [ ] Dashboard menampilkan data dengan benar

---

**Dibuat:** 3 Januari 2026  
**Status:** Siap Digunakan

**SOLUSI TERCEPAT:** Jalankan `AddGuruData.bat` lalu logout dan login lagi! ✨
