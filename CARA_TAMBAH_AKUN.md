# Cara Menambahkan Akun ke MongoDB

## Metode 1: Menggunakan MongoDB Compass (Recommended - Mudah)

### Langkah-langkah:

1. **Buka MongoDB Compass**
   - Connect ke `mongodb://localhost:27017`
   - Pilih database `PengajuanSuratIzin`

2. **Tambah Akun Manual**

#### Untuk ADMIN:
- Klik collection `Users` → Add Data → Insert Document
- Copy paste JSON ini:
```json
{
  "Username": "admin",
  "Password": "admin123",
  "FullName": "Administrator Sistem",
  "Email": "admin@sekolah.com",
  "Role": 3,
  "CreatedAt": {"$date": "2026-01-03T00:00:00.000Z"}
}
```

#### Untuk GURU:
1. Tambah ke collection `Users`:
```json
{
  "Username": "guru1",
  "Password": "guru123",
  "FullName": "Budi Santoso, S.Pd",
  "Email": "budi.santoso@sekolah.com",
  "Role": 2,
  "CreatedAt": {"$date": "2026-01-03T00:00:00.000Z"}
}
```

2. Copy `_id` yang baru dibuat (contoh: `67776f8a9b1234567890abcd`)

3. Tambah ke collection `Gurus`:
```json
{
  "UserId": {"$oid": "67776f8a9b1234567890abcd"},
  "NIP": "198501012010011001",
  "MataPelajaran": "Matematika",
  "WaliKelas": "XII IPA 1",
  "NoTelepon": "081234567890"
}
```

#### Untuk SISWA:
1. Tambah ke collection `Users`:
```json
{
  "Username": "siswa1",
  "Password": "siswa123",
  "FullName": "Ahmad Rizki Pratama",
  "Email": "ahmad.rizki@siswa.com",
  "Role": 1,
  "CreatedAt": {"$date": "2026-01-03T00:00:00.000Z"}
}
```

2. Copy `_id` yang baru dibuat

3. Tambah ke collection `Siswas`:
```json
{
  "UserId": {"$oid": "PASTE_ID_DISINI"},
  "NIS": "2024001",
  "Kelas": "XII IPA 1",
  "Jurusan": "IPA",
  "NoTelepon": "081234567801",
  "Alamat": "Jl. Merdeka No. 10, Jakarta"
}
```

---

## Metode 2: Menggunakan MongoDB Shell (mongosh)

### Langkah-langkah:

1. **Buka Command Prompt / Terminal**

2. **Jalankan mongosh**
```bash
mongosh
```

3. **Jalankan script**
```bash
load("SeedMoreUsers.js")
```

Atau copy paste isi file `SeedMoreUsers.js` langsung ke mongosh.

---

## Metode 3: Menggunakan MongoDB Shell dengan File

```bash
mongosh mongodb://localhost:27017/PengajuanSuratIzin SeedMoreUsers.js
```

---

## Daftar Akun yang Akan Dibuat

### ADMIN (2 akun)
| Username | Password | Nama |
|----------|----------|------|
| admin | admin123 | Administrator Sistem |
| admin2 | admin123 | Admin Kedua |

### GURU (4 akun)
| Username | Password | Nama | Wali Kelas |
|----------|----------|------|------------|
| guru1 | guru123 | Budi Santoso, S.Pd | XII IPA 1 |
| guru2 | guru123 | Siti Nurhaliza, S.Pd | XII IPA 2 |
| guru3 | guru123 | Ahmad Dahlan, M.Pd | XII IPS 1 |
| guru4 | guru123 | Dewi Lestari, S.Pd | XII IPS 2 |

### SISWA (10 akun)
| Username | Password | Nama | Kelas |
|----------|----------|------|-------|
| siswa1 | siswa123 | Ahmad Rizki Pratama | XII IPA 1 |
| siswa2 | siswa123 | Siti Aisyah Putri | XII IPA 1 |
| siswa3 | siswa123 | Muhammad Farhan | XII IPA 2 |
| siswa4 | siswa123 | Dewi Anggraini | XII IPA 2 |
| siswa5 | siswa123 | Budi Setiawan | XII IPS 1 |
| siswa6 | siswa123 | Rina Wulandari | XII IPS 1 |
| siswa7 | siswa123 | Andi Wijaya | XII IPS 2 |
| siswa8 | siswa123 | Lina Marlina | XII IPS 2 |
| siswa9 | siswa123 | Rudi Hartono | XII IPA 1 |
| siswa10 | siswa123 | Maya Sari | XII IPA 2 |

---

## Verifikasi Data

Setelah menambahkan data, cek di MongoDB Compass:

1. **Collection Users** - Harus ada 16 users (2 admin + 4 guru + 10 siswa)
2. **Collection Gurus** - Harus ada 4 guru
3. **Collection Siswas** - Harus ada 10 siswa

Atau jalankan di mongosh:
```javascript
use PengajuanSuratIzin
db.Users.countDocuments({Role: 3})  // Admin
db.Users.countDocuments({Role: 2})  // Guru
db.Users.countDocuments({Role: 1})  // Siswa
```

### Diagnosa Data Guru (Jika Verifikasi Izin Error)

Jika halaman Verifikasi Izin tidak bisa dibuka saat login sebagai Guru, jalankan script diagnosa:

```bash
mongosh < FixGuruData.js
```

Atau copy-paste isi file `FixGuruData.js` ke MongoDB Compass > mongosh tab.

Script ini akan:
- Menampilkan semua user guru dan status data mereka
- Mengecek apakah setiap guru memiliki entry di collection Gurus
- Menampilkan jumlah siswa per kelas
- Memberikan instruksi untuk memperbaiki data yang hilang

**Lihat file `TROUBLESHOOTING_VERIFIKASI.md` untuk panduan lengkap troubleshooting.**

---

## Troubleshooting

### Error: "duplicate key error"
- Username sudah ada di database
- Ganti username dengan yang lain

### Error: "Cannot read property '_id'"
- User belum dibuat
- Pastikan insert User dulu sebelum insert Guru/Siswa

### Password tidak bisa login
- Pastikan password sama persis (case sensitive)
- Default password:
  - Admin: `admin123`
  - Guru: `guru123`
  - Siswa: `siswa123`

---

## Tips

1. **Untuk testing**, gunakan akun yang sudah ada:
   - admin / 123456
   - guru1 / 123456
   - siswa1 / 123456

2. **Untuk production**, ganti semua password dengan yang lebih kuat

3. **Backup database** sebelum menambah data banyak:
```bash
mongodump --db PengajuanSuratIzin --out backup
```

---

**Selamat mencoba!** 🎉
