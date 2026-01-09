// MongoDB Script untuk menambahkan akun baru
// Jalankan script ini di MongoDB Compass atau mongosh

// Gunakan database PengajuanSuratIzin
use PengajuanSuratIzin

// ========================================
// 1. TAMBAH AKUN ADMIN
// ========================================

// Insert Admin Users
db.Users.insertMany([
    {
        Username: "admin",
        Password: "admin123",
        FullName: "Administrator Sistem",
        Email: "admin@sekolah.com",
        Role: 3,
        CreatedAt: new Date()
    },
    {
        Username: "admin2",
        Password: "admin123",
        FullName: "Admin Kedua",
        Email: "admin2@sekolah.com",
        Role: 3,
        CreatedAt: new Date()
    }
])

print("✓ Admin users berhasil ditambahkan")

// ========================================
// 2. TAMBAH AKUN GURU
// ========================================

// Insert Guru Users
var guruUsers = db.Users.insertMany([
    {
        Username: "guru1",
        Password: "guru123",
        FullName: "Budi Santoso, S.Pd",
        Email: "budi.santoso@sekolah.com",
        Role: 2,
        CreatedAt: new Date()
    },
    {
        Username: "guru2",
        Password: "guru123",
        FullName: "Siti Nurhaliza, S.Pd",
        Email: "siti.nurhaliza@sekolah.com",
        Role: 2,
        CreatedAt: new Date()
    },
    {
        Username: "guru3",
        Password: "guru123",
        FullName: "Ahmad Dahlan, M.Pd",
        Email: "ahmad.dahlan@sekolah.com",
        Role: 2,
        CreatedAt: new Date()
    },
    {
        Username: "guru4",
        Password: "guru123",
        FullName: "Dewi Lestari, S.Pd",
        Email: "dewi.lestari@sekolah.com",
        Role: 2,
        CreatedAt: new Date()
    }
])

print("✓ Guru users berhasil ditambahkan")

// Get guru user IDs
var guru1Id = db.Users.findOne({Username: "guru1"})._id
var guru2Id = db.Users.findOne({Username: "guru2"})._id
var guru3Id = db.Users.findOne({Username: "guru3"})._id
var guru4Id = db.Users.findOne({Username: "guru4"})._id

// Insert Guru Details
db.Gurus.insertMany([
    {
        UserId: guru1Id,
        NIP: "198501012010011001",
        MataPelajaran: "Matematika",
        WaliKelas: "XII IPA 1",
        NoTelepon: "081234567890"
    },
    {
        UserId: guru2Id,
        NIP: "198703152011012002",
        MataPelajaran: "Bahasa Indonesia",
        WaliKelas: "XII IPA 2",
        NoTelepon: "081234567891"
    },
    {
        UserId: guru3Id,
        NIP: "198205102009011003",
        MataPelajaran: "Fisika",
        WaliKelas: "XII IPS 1",
        NoTelepon: "081234567892"
    },
    {
        UserId: guru4Id,
        NIP: "199001202012012004",
        MataPelajaran: "Kimia",
        WaliKelas: "XII IPS 2",
        NoTelepon: "081234567893"
    }
])

print("✓ Guru details berhasil ditambahkan")

// ========================================
// 3. TAMBAH AKUN SISWA
// ========================================

// Insert Siswa Users
var siswaUsers = db.Users.insertMany([
    {
        Username: "siswa1",
        Password: "siswa123",
        FullName: "Ahmad Rizki Pratama",
        Email: "ahmad.rizki@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa2",
        Password: "siswa123",
        FullName: "Siti Aisyah Putri",
        Email: "siti.aisyah@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa3",
        Password: "siswa123",
        FullName: "Muhammad Farhan",
        Email: "muhammad.farhan@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa4",
        Password: "siswa123",
        FullName: "Dewi Anggraini",
        Email: "dewi.anggraini@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa5",
        Password: "siswa123",
        FullName: "Budi Setiawan",
        Email: "budi.setiawan@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa6",
        Password: "siswa123",
        FullName: "Rina Wulandari",
        Email: "rina.wulandari@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa7",
        Password: "siswa123",
        FullName: "Andi Wijaya",
        Email: "andi.wijaya@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa8",
        Password: "siswa123",
        FullName: "Lina Marlina",
        Email: "lina.marlina@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa9",
        Password: "siswa123",
        FullName: "Rudi Hartono",
        Email: "rudi.hartono@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    },
    {
        Username: "siswa10",
        Password: "siswa123",
        FullName: "Maya Sari",
        Email: "maya.sari@siswa.com",
        Role: 1,
        CreatedAt: new Date()
    }
])

print("✓ Siswa users berhasil ditambahkan")

// Get siswa user IDs
var siswa1Id = db.Users.findOne({Username: "siswa1"})._id
var siswa2Id = db.Users.findOne({Username: "siswa2"})._id
var siswa3Id = db.Users.findOne({Username: "siswa3"})._id
var siswa4Id = db.Users.findOne({Username: "siswa4"})._id
var siswa5Id = db.Users.findOne({Username: "siswa5"})._id
var siswa6Id = db.Users.findOne({Username: "siswa6"})._id
var siswa7Id = db.Users.findOne({Username: "siswa7"})._id
var siswa8Id = db.Users.findOne({Username: "siswa8"})._id
var siswa9Id = db.Users.findOne({Username: "siswa9"})._id
var siswa10Id = db.Users.findOne({Username: "siswa10"})._id

// Insert Siswa Details
db.Siswas.insertMany([
    {
        UserId: siswa1Id,
        NIS: "2024001",
        Kelas: "XII IPA 1",
        Jurusan: "IPA",
        NoTelepon: "081234567801",
        Alamat: "Jl. Merdeka No. 10, Jakarta"
    },
    {
        UserId: siswa2Id,
        NIS: "2024002",
        Kelas: "XII IPA 1",
        Jurusan: "IPA",
        NoTelepon: "081234567802",
        Alamat: "Jl. Sudirman No. 25, Jakarta"
    },
    {
        UserId: siswa3Id,
        NIS: "2024003",
        Kelas: "XII IPA 2",
        Jurusan: "IPA",
        NoTelepon: "081234567803",
        Alamat: "Jl. Gatot Subroto No. 15, Jakarta"
    },
    {
        UserId: siswa4Id,
        NIS: "2024004",
        Kelas: "XII IPA 2",
        Jurusan: "IPA",
        NoTelepon: "081234567804",
        Alamat: "Jl. Thamrin No. 30, Jakarta"
    },
    {
        UserId: siswa5Id,
        NIS: "2024005",
        Kelas: "XII IPS 1",
        Jurusan: "IPS",
        NoTelepon: "081234567805",
        Alamat: "Jl. Kuningan No. 5, Jakarta"
    },
    {
        UserId: siswa6Id,
        NIS: "2024006",
        Kelas: "XII IPS 1",
        Jurusan: "IPS",
        NoTelepon: "081234567806",
        Alamat: "Jl. Senayan No. 12, Jakarta"
    },
    {
        UserId: siswa7Id,
        NIS: "2024007",
        Kelas: "XII IPS 2",
        Jurusan: "IPS",
        NoTelepon: "081234567807",
        Alamat: "Jl. Menteng No. 8, Jakarta"
    },
    {
        UserId: siswa8Id,
        NIS: "2024008",
        Kelas: "XII IPS 2",
        Jurusan: "IPS",
        NoTelepon: "081234567808",
        Alamat: "Jl. Kemang No. 20, Jakarta"
    },
    {
        UserId: siswa9Id,
        NIS: "2024009",
        Kelas: "XII IPA 1",
        Jurusan: "IPA",
        NoTelepon: "081234567809",
        Alamat: "Jl. Cikini No. 18, Jakarta"
    },
    {
        UserId: siswa10Id,
        NIS: "2024010",
        Kelas: "XII IPA 2",
        Jurusan: "IPA",
        NoTelepon: "081234567810",
        Alamat: "Jl. Tebet No. 22, Jakarta"
    }
])

print("✓ Siswa details berhasil ditambahkan")

// ========================================
// SUMMARY
// ========================================

print("\n========================================")
print("SUMMARY - Data berhasil ditambahkan:")
print("========================================")
print("Admin: " + db.Users.countDocuments({Role: 3}))
print("Guru: " + db.Users.countDocuments({Role: 2}))
print("Siswa: " + db.Users.countDocuments({Role: 1}))
print("========================================\n")

print("DAFTAR AKUN LOGIN:")
print("========================================")
print("\nADMIN:")
print("- admin / admin123")
print("- admin2 / admin123")
print("\nGURU:")
print("- guru1 / guru123 (Wali Kelas XII IPA 1)")
print("- guru2 / guru123 (Wali Kelas XII IPA 2)")
print("- guru3 / guru123 (Wali Kelas XII IPS 1)")
print("- guru4 / guru123 (Wali Kelas XII IPS 2)")
print("\nSISWA:")
print("- siswa1 / siswa123 (XII IPA 1)")
print("- siswa2 / siswa123 (XII IPA 1)")
print("- siswa3 / siswa123 (XII IPA 2)")
print("- siswa4 / siswa123 (XII IPA 2)")
print("- siswa5 / siswa123 (XII IPS 1)")
print("- siswa6 / siswa123 (XII IPS 1)")
print("- siswa7 / siswa123 (XII IPS 2)")
print("- siswa8 / siswa123 (XII IPS 2)")
print("- siswa9 / siswa123 (XII IPA 1)")
print("- siswa10 / siswa123 (XII IPA 2)")
print("========================================\n")
