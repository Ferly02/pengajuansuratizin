// Script untuk menambahkan data detail guru yang hilang
// Jalankan: mongosh mongodb://localhost:27017/PengajuanSuratIzin --file AddGuruData.js

db = db.getSiblingDB('PengajuanSuratIzin');

print("\n========================================")
print("MENAMBAHKAN DATA DETAIL GURU")
print("========================================\n")

// Cari semua user dengan role Guru yang belum memiliki data detail
var guruUsers = db.Users.find({ Role: 2 }).toArray()
var added = 0
var skipped = 0

guruUsers.forEach(function(user) {
    // Cek apakah sudah ada data detail
    var existingGuru = db.Gurus.findOne({ UserId: user._id })
    
    if (existingGuru) {
        print("⊘ Skip: " + user.Username + " (sudah memiliki data)")
        skipped++
    } else {
        // Tentukan data berdasarkan username
        var guruData = {}
        
        if (user.Username === "guru1") {
            guruData = {
                UserId: user._id,
                NIP: "198501012010011001",
                MataPelajaran: "Matematika",
                WaliKelas: "XII IPA 1",
                NoTelepon: "081234567890"
            }
        } else if (user.Username === "guru2") {
            guruData = {
                UserId: user._id,
                NIP: "198703152011012002",
                MataPelajaran: "Bahasa Indonesia",
                WaliKelas: "XII IPA 2",
                NoTelepon: "081234567891"
            }
        } else if (user.Username === "guru3") {
            guruData = {
                UserId: user._id,
                NIP: "198205102009011003",
                MataPelajaran: "Fisika",
                WaliKelas: "XII IPS 1",
                NoTelepon: "081234567892"
            }
        } else if (user.Username === "guru4") {
            guruData = {
                UserId: user._id,
                NIP: "199001202012012004",
                MataPelajaran: "Kimia",
                WaliKelas: "XII IPS 2",
                NoTelepon: "081234567893"
            }
        } else {
            // Guru lain, gunakan data default
            guruData = {
                UserId: user._id,
                NIP: "199999999999999999",
                MataPelajaran: "Umum",
                WaliKelas: "XII IPA 1",
                NoTelepon: "081234567899"
            }
        }
        
        // Insert data guru
        db.Gurus.insertOne(guruData)
        print("✓ Ditambahkan: " + user.Username + " (" + user.FullName + ")")
        print("  - Wali Kelas: " + guruData.WaliKelas)
        print("  - Mata Pelajaran: " + guruData.MataPelajaran)
        added++
    }
})

print("\n========================================")
print("HASIL:")
print("========================================")
print("Total guru: " + guruUsers.length)
print("Ditambahkan: " + added)
print("Dilewati: " + skipped)

if (added > 0) {
    print("\n✓ Data guru berhasil ditambahkan!")
    print("Sekarang coba login lagi dan buka dashboard.")
} else {
    print("\n⊘ Tidak ada data yang ditambahkan.")
    print("Semua guru sudah memiliki data lengkap.")
}

print("========================================\n")
