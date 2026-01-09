using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace eXpressAPP.Models;

public class User
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public enum UserRole
{
    Siswa = 1,
    Guru = 2,
    Admin = 3
}

public class Siswa
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;
    
    public string NIS { get; set; } = string.Empty;
    public string Kelas { get; set; } = string.Empty;
    public string Jurusan { get; set; } = string.Empty;
    public string NoTelepon { get; set; } = string.Empty;
    public string Alamat { get; set; } = string.Empty;
    
    // Navigation properties (populated manually)
    [BsonIgnore]
    public User? User { get; set; }
}

public class Guru
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;
    
    public string NIP { get; set; } = string.Empty;
    public string MataPelajaran { get; set; } = string.Empty;
    public string WaliKelas { get; set; } = string.Empty;
    public string NoTelepon { get; set; } = string.Empty;
    
    [BsonIgnore]
    public User? User { get; set; }
}

public class JenisIzin
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    public string Nama { get; set; } = string.Empty;
    public string Deskripsi { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class Izin
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string SiswaId { get; set; } = string.Empty;
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string JenisIzinId { get; set; } = string.Empty;
    
    public DateTime TanggalMulai { get; set; }
    public DateTime TanggalSelesai { get; set; }
    public string Alasan { get; set; } = string.Empty;
    public string? FileBukti { get; set; }
    public StatusIzin Status { get; set; } = StatusIzin.Menunggu;
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string? VerifiedByGuruId { get; set; }
    
    public string? CatatanGuru { get; set; }
    public DateTime TanggalPengajuan { get; set; } = DateTime.Now;
    public DateTime? TanggalVerifikasi { get; set; }
    
    [BsonIgnore]
    public Siswa? Siswa { get; set; }
    
    [BsonIgnore]
    public JenisIzin? JenisIzin { get; set; }
    
    [BsonIgnore]
    public Guru? VerifiedByGuru { get; set; }
}

public enum StatusIzin
{
    Menunggu = 1,
    Disetujui = 2,
    Ditolak = 3
}

public class Notifikasi
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId { get; set; } = string.Empty;
    
    public string Judul { get; set; } = string.Empty;
    public string Pesan { get; set; } = string.Empty;
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IzinId { get; set; }
    
    [BsonIgnore]
    public User? User { get; set; }
}
