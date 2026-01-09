using MongoDB.Driver;
using eXpressAPP.Models;

namespace eXpressAPP.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDb") ?? "mongodb://localhost:27017";
        var databaseName = configuration["MongoDbSettings:DatabaseName"] ?? "PengajuanSuratIzin";
        
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
        
        // Seed data jika collection kosong
        SeedData();
    }

    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
    public IMongoCollection<Siswa> Siswas => _database.GetCollection<Siswa>("Siswas");
    public IMongoCollection<Guru> Gurus => _database.GetCollection<Guru>("Gurus");
    public IMongoCollection<JenisIzin> JenisIzins => _database.GetCollection<JenisIzin>("JenisIzins");
    public IMongoCollection<Izin> Izins => _database.GetCollection<Izin>("Izins");
    public IMongoCollection<Notifikasi> Notifikasis => _database.GetCollection<Notifikasi>("Notifikasis");

    private void SeedData()
    {
        // Seed Jenis Izin
        if (!JenisIzins.Find(_ => true).Any())
        {
            var jenisIzins = new List<JenisIzin>
            {
                new JenisIzin { Nama = "Sakit", Deskripsi = "Izin karena sakit", IsActive = true },
                new JenisIzin { Nama = "Izin Keluarga", Deskripsi = "Izin urusan keluarga", IsActive = true },
                new JenisIzin { Nama = "Acara Keluarga", Deskripsi = "Menghadiri acara keluarga", IsActive = true },
                new JenisIzin { Nama = "Keperluan Pribadi", Deskripsi = "Keperluan pribadi lainnya", IsActive = true }
            };
            JenisIzins.InsertMany(jenisIzins);
        }

        // Seed Users
        if (!Users.Find(_ => true).Any())
        {
            var users = new List<User>
            {
                new User { Username = "admin", Password = "admin123", FullName = "Administrator", Email = "admin@sekolah.com", Role = UserRole.Admin },
                new User { Username = "guru1", Password = "guru123", FullName = "Budi Santoso", Email = "budi@sekolah.com", Role = UserRole.Guru },
                new User { Username = "siswa1", Password = "siswa123", FullName = "Ahmad Rizki", Email = "ahmad@siswa.com", Role = UserRole.Siswa }
            };
            Users.InsertMany(users);

            // Get inserted user IDs
            var adminUser = Users.Find(u => u.Username == "admin").FirstOrDefault();
            var guruUser = Users.Find(u => u.Username == "guru1").FirstOrDefault();
            var siswaUser = Users.Find(u => u.Username == "siswa1").FirstOrDefault();

            // Seed Guru
            if (guruUser != null)
            {
                var guru = new Guru
                {
                    UserId = guruUser.Id!,
                    NIP = "198501012010011001",
                    MataPelajaran = "Matematika",
                    WaliKelas = "XII IPA 1",
                    NoTelepon = "081234567890"
                };
                Gurus.InsertOne(guru);
            }

            // Seed Siswa
            if (siswaUser != null)
            {
                var siswa = new Siswa
                {
                    UserId = siswaUser.Id!,
                    NIS = "2024001",
                    Kelas = "XII IPA 1",
                    Jurusan = "IPA",
                    NoTelepon = "081234567891",
                    Alamat = "Jl. Contoh No. 123"
                };
                Siswas.InsertOne(siswa);
            }
        }
    }
}
