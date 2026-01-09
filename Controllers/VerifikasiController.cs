using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using eXpressAPP.Data;
using eXpressAPP.Models;

namespace eXpressAPP.Controllers;

public class VerifikasiController : Controller
{
    private readonly MongoDbContext _context;

    public VerifikasiController(MongoDbContext context)
    {
        _context = context;
    }

    // Guru - Daftar Izin untuk Verifikasi
    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var guru = await _context.Gurus
            .Find(g => g.UserId == userId)
            .FirstOrDefaultAsync();
        
        if (guru == null)
        {
            // Guru data not found - show helpful error message
            var username = HttpContext.Session.GetString("Username");
            ViewBag.ErrorTitle = "Data Guru Tidak Ditemukan";
            ViewBag.ErrorMessage = $"Akun guru '{username}' belum memiliki data lengkap di sistem.";
            ViewBag.ErrorSolution = "Silakan hubungi administrator untuk menambahkan data guru Anda, atau jalankan script diagnosa untuk memperbaiki data.";
            ViewBag.ErrorSteps = new List<string>
            {
                "Jalankan file RunDiagnostic.bat untuk mengecek data guru",
                "Atau buka file README_FIX_VERIFIKASI.md untuk panduan lengkap",
                "Hubungi administrator jika masih ada masalah"
            };
            return View("Error");
        }

        // Get all siswa in this class
        var siswasInClass = await _context.Siswas
            .Find(s => s.Kelas == guru.WaliKelas)
            .ToListAsync();

        if (!siswasInClass.Any())
        {
            ViewBag.WaliKelas = guru.WaliKelas;
            ViewBag.Message = "Belum ada siswa di kelas " + guru.WaliKelas;
            return View(new List<Izin>());
        }

        var siswaIds = siswasInClass.Select(s => s.Id!).ToList();

        // Get izins for these students
        var izins = await _context.Izins
            .Find(i => siswaIds.Contains(i.SiswaId))
            .SortByDescending(i => i.TanggalPengajuan)
            .ToListAsync();

        // Populate related data
        foreach (var izin in izins)
        {
            izin.Siswa = siswasInClass.FirstOrDefault(s => s.Id == izin.SiswaId);
            
            if (izin.Siswa != null)
            {
                izin.Siswa.User = await _context.Users
                    .Find(u => u.Id == izin.Siswa.UserId)
                    .FirstOrDefaultAsync();
            }

            izin.JenisIzin = await _context.JenisIzins
                .Find(j => j.Id == izin.JenisIzinId)
                .FirstOrDefaultAsync();
        }

        ViewBag.WaliKelas = guru.WaliKelas;
        ViewBag.Message = izins.Any() ? null : "Belum ada pengajuan izin dari siswa.";
        
        return View(izins);
    }

    // Guru - Verifikasi Izin
    [HttpPost]
    public async Task<IActionResult> Verifikasi(string id, StatusIzin status, string? catatanGuru)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var guru = await _context.Gurus
            .Find(g => g.UserId == userId)
            .FirstOrDefaultAsync();
        
        if (guru == null) return RedirectToAction("Index", "Dashboard");

        var izin = await _context.Izins
            .Find(i => i.Id == id)
            .FirstOrDefaultAsync();

        if (izin == null) return NotFound();

        // Update izin
        var update = Builders<Izin>.Update
            .Set(i => i.Status, status)
            .Set(i => i.VerifiedByGuruId, guru.Id)
            .Set(i => i.CatatanGuru, catatanGuru)
            .Set(i => i.TanggalVerifikasi, DateTime.Now);

        await _context.Izins.UpdateOneAsync(i => i.Id == id, update);

        // Get siswa info for notification
        var siswa = await _context.Siswas
            .Find(s => s.Id == izin.SiswaId)
            .FirstOrDefaultAsync();

        if (siswa != null)
        {
            // Kirim notifikasi ke siswa
            var notifikasi = new Notifikasi
            {
                UserId = siswa.UserId,
                Judul = status == StatusIzin.Disetujui ? "Izin Disetujui" : "Izin Ditolak",
                Pesan = $"Pengajuan izin Anda telah {(status == StatusIzin.Disetujui ? "disetujui" : "ditolak")} oleh guru",
                IzinId = izin.Id
            };
            await _context.Notifikasis.InsertOneAsync(notifikasi);
        }

        TempData["Success"] = $"Izin berhasil {(status == StatusIzin.Disetujui ? "disetujui" : "ditolak")}!";
        return RedirectToAction("Index");
    }
}
