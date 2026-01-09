# Cara Memperbaiki Error Verifikasi Izin

## Masalah
Halaman **Verifikasi Izin** tidak bisa dibuka saat login sebagai Guru.

## Penyebab
Guru yang login tidak memiliki data lengkap di collection `Gurus` di MongoDB, atau WaliKelas tidak sesuai dengan kelas siswa.

## Solusi Cepat (Windows)

### Langkah 1: Jalankan Diagnosa
Double-click file `RunDiagnostic.bat` atau jalankan di Command Prompt:
```cmd
RunDiagnostic.bat
```

Script ini akan menampilkan:
- ✓ Guru mana yang sudah memiliki data lengkap
- ✗ Guru mana yang belum memiliki data
- Jumlah siswa per kelas
- Instruksi untuk memperbaiki data yang hilang

### Langkah 2: Perbaiki Data

#### Opsi A: Jalankan Seed Script (Jika Database Kosong)
Double-click file `RunSeedData.bat` atau jalankan:
```cmd
RunSeedData.bat
```

Script ini akan menambahkan:
- 2 Admin (admin, admin2)
- 4 Guru (guru1-4) dengan data lengkap
- 10 Siswa tersebar di 4 kelas

#### Opsi B: Tambah Data Guru Manual (Jika Hanya Guru Tertentu yang Bermasalah)

1. Buka MongoDB Compass
2. Connect ke `mongodb://localhost:27017`
3. Pilih database `PengajuanSuratIzin`
4. Buka collection `Users`, cari user guru yang bermasalah
5. Copy `_id` dari user tersebut
6. Buka collection `Gurus`, klik "Add Data" → "Insert Document"
7. Paste JSON berikut (ganti USER_ID dengan _id yang dicopy):

```json
{
  "UserId": {"$oid": "PASTE_USER_ID_DISINI"},
  "NIP": "198501012010011001",
  "MataPelajaran": "Matematika",
  "WaliKelas": "XII IPA 1",
  "NoTelepon": "081234567890"
}
```

**PENTING:** Pastikan `WaliKelas` sesuai dengan kelas yang ada siswa-nya!

### Langkah 3: Verifikasi
1. Jalankan `RunDiagnostic.bat` lagi untuk memastikan semua guru sudah memiliki data
2. Login ke aplikasi dengan akun guru
3. Buka menu "Verifikasi Izin"
4. Halaman harus terbuka dengan sukses

## Solusi Manual (Tanpa Batch File)

### Menggunakan mongosh
```bash
# Jalankan diagnosa
mongosh mongodb://localhost:27017/PengajuanSuratIzin --file FixGuruData.js

# Atau jalankan seed data
mongosh mongodb://localhost:27017/PengajuanSuratIzin --file SeedMoreUsers.js
```

### Menggunakan MongoDB Compass
1. Buka MongoDB Compass
2. Connect ke `mongodb://localhost:27017`
3. Pilih database `PengajuanSuratIzin`
4. Klik tab "mongosh" di bagian bawah
5. Copy-paste isi file `FixGuruData.js` atau `SeedMoreUsers.js`
6. Tekan Enter

## Akun Login Default

Setelah menjalankan seed script:

### Admin
- Username: `admin` | Password: `admin123`
- Username: `admin2` | Password: `admin123`

### Guru
- Username: `guru1` | Password: `guru123` | Wali Kelas: XII IPA 1
- Username: `guru2` | Password: `guru123` | Wali Kelas: XII IPA 2
- Username: `guru3` | Password: `guru123` | Wali Kelas: XII IPS 1
- Username: `guru4` | Password: `guru123` | Wali Kelas: XII IPS 2

### Siswa
- Username: `siswa1-10` | Password: `siswa123` | Kelas: XII IPA 1, XII IPA 2, XII IPS 1, XII IPS 2

## Troubleshooting Lanjutan

Jika masih ada masalah, baca file lengkap:
- `TROUBLESHOOTING_VERIFIKASI.md` - Panduan troubleshooting lengkap
- `CARA_TAMBAH_AKUN.md` - Cara menambah akun manual

## Checklist Verifikasi

- [ ] MongoDB service berjalan
- [ ] Database `PengajuanSuratIzin` ada
- [ ] Collection `Users` memiliki user dengan Role: 2 (Guru)
- [ ] Collection `Gurus` memiliki entry untuk setiap user guru
- [ ] Collection `Siswas` memiliki siswa di kelas yang sama dengan WaliKelas guru
- [ ] Login dengan akun guru berhasil
- [ ] Halaman Verifikasi Izin bisa dibuka

## Kontak Support

Jika masih ada masalah:
1. Cek log error di browser console (F12)
2. Cek log error di terminal aplikasi
3. Screenshot error dan kirim ke developer
