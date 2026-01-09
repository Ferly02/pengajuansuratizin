// Script untuk memperbaiki data Guru di MongoDB
// Jalankan di mongosh dengan perintah: mongosh < FixGuruData.js
// Atau copy-paste isi script ini ke MongoDB Compass > mongosh tab

// Gunakan database PengajuanSuratIzin
db = db.getSiblingDB('PengajuanSuratIzin');

print("\n========================================")
print("CEK & PERBAIKI DATA GURU")
print("========================================\n")

// Cek semua user dengan role Guru (Role: 2)
var guruUsers = db.Users.find({ Role: 2 }).toArray()

print("Total User Guru: " + guruUsers.length)

var gurusWithoutDetail = []

guruUsers.forEach(function(user) {
    print("\nCek Guru: " + user.Username + " (" + user.FullName + ")")
    
    // Cek apakah guru ini sudah ada di collection Gurus
    var guruDetail = db.Gurus.findOne({ UserId: user._id })
    
    if (guruDetail) {
        print("  ✓ Data guru sudah ada")
        print("  - NIP: " + guruDetail.NIP)
        print("  - Wali Kelas: " + guruDetail.WaliKelas)
        print("  - Mata Pelajaran: " + guruDetail.MataPelajaran)
        
        // Cek apakah ada siswa di kelas ini
        var siswaCount = db.Siswas.countDocuments({ Kelas: guruDetail.WaliKelas })
        print("  - Jumlah Siswa di Kelas: " + siswaCount)
        
        if (siswaCount === 0) {
            print("  ⚠ WARNING: Tidak ada siswa di kelas " + guruDetail.WaliKelas)
        }
    } else {
        print("  ✗ Data guru BELUM ada - PERLU DITAMBAHKAN!")
        gurusWithoutDetail.push(user)
    }
})

print("\n========================================")
print("DAFTAR GURU LENGKAP:")
print("========================================\n")

var allGurus = db.Gurus.find().toArray()

if (allGurus.length === 0) {
    print("⚠ TIDAK ADA DATA GURU DI COLLECTION GURUS!")
    print("Silakan jalankan SeedMoreUsers.js terlebih dahulu")
} else {
    allGurus.forEach(function(guru) {
        var user = db.Users.findOne({ _id: guru.UserId })
        if (user) {
            print("Username: " + user.Username)
            print("Nama: " + user.FullName)
            print("NIP: " + guru.NIP)
            print("Wali Kelas: " + guru.WaliKelas)
            print("Mata Pelajaran: " + guru.MataPelajaran)
            
            var siswaCount = db.Siswas.countDocuments({ Kelas: guru.WaliKelas })
            print("Jumlah Siswa: " + siswaCount)
            print("---")
        }
    })
}

print("\n========================================")
print("DAFTAR KELAS DAN SISWA:")
print("========================================\n")

var kelasList = db.Siswas.distinct("Kelas")
kelasList.forEach(function(kelas) {
    var count = db.Siswas.countDocuments({ Kelas: kelas })
    var waliKelas = db.Gurus.findOne({ WaliKelas: kelas })
    
    print("Kelas: " + kelas)
    print("  Jumlah Siswa: " + count)
    if (waliKelas) {
        var guruUser = db.Users.findOne({ _id: waliKelas.UserId })
        print("  Wali Kelas: " + (guruUser ? guruUser.FullName : "Tidak ada"))
    } else {
        print("  Wali Kelas: ⚠ BELUM ADA GURU")
    }
    print("")
})

if (gurusWithoutDetail.length > 0) {
    print("\n========================================")
    print("CARA MENAMBAHKAN DATA GURU YANG HILANG:")
    print("========================================\n")
    
    gurusWithoutDetail.forEach(function(user) {
        print("// Untuk guru: " + user.Username + " (" + user.FullName + ")")
        print("db.Gurus.insertOne({")
        print("  UserId: ObjectId('" + user._id + "'),")
        print("  NIP: '198501012010011001',")
        print("  MataPelajaran: 'Matematika',")
        print("  WaliKelas: 'XII IPA 1',")
        print("  NoTelepon: '081234567890'")
        print("})\n")
    })
}

print("\n========================================")
print("KESIMPULAN:")
print("========================================")
print("Total User Guru: " + guruUsers.length)
print("Total Data Guru: " + allGurus.length)
print("Guru tanpa detail: " + gurusWithoutDetail.length)
print("========================================\n")
