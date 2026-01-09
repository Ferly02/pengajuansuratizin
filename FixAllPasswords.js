// Script untuk memperbaiki semua password ke default yang benar
// Jalankan: mongosh mongodb://localhost:27017/PengajuanSuratIzin --file FixAllPasswords.js

db = db.getSiblingDB('PengajuanSuratIzin');

print("\n========================================")
print("PERBAIKI SEMUA PASSWORD")
print("========================================\n")

// Update password Admin
var adminResult = db.Users.updateMany(
    { Role: 3 },
    { $set: { Password: "admin123" } }
)
print("✓ Password Admin diupdate ke: admin123")
print("  Jumlah admin yang diupdate: " + adminResult.modifiedCount)

// Update password Guru
var guruResult = db.Users.updateMany(
    { Role: 2 },
    { $set: { Password: "guru123" } }
)
print("✓ Password Guru diupdate ke: guru123")
print("  Jumlah guru yang diupdate: " + guruResult.modifiedCount)

// Update password Siswa
var siswaResult = db.Users.updateMany(
    { Role: 1 },
    { $set: { Password: "siswa123" } }
)
print("✓ Password Siswa diupdate ke: siswa123")
print("  Jumlah siswa yang diupdate: " + siswaResult.modifiedCount)

print("\n========================================")
print("VERIFIKASI PASSWORD:")
print("========================================\n")

// Cek beberapa user
var admin = db.Users.findOne({ Username: "admin" })
var guru1 = db.Users.findOne({ Username: "guru1" })
var siswa1 = db.Users.findOne({ Username: "siswa1" })

if (admin) {
    print("Admin:")
    print("  Username: admin")
    print("  Password: " + admin.Password + (admin.Password === "admin123" ? " ✓" : " ✗"))
}

if (guru1) {
    print("\nGuru:")
    print("  Username: guru1")
    print("  Password: " + guru1.Password + (guru1.Password === "guru123" ? " ✓" : " ✗"))
}

if (siswa1) {
    print("\nSiswa:")
    print("  Username: siswa1")
    print("  Password: " + siswa1.Password + (siswa1.Password === "siswa123" ? " ✓" : " ✗"))
}

print("\n========================================")
print("SELESAI!")
print("========================================")
print("\nSekarang login dengan:")
print("  Admin: admin / admin123")
print("  Guru: guru1 / guru123")
print("  Siswa: siswa1 / siswa123")
print("========================================\n")
