using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using eXpressAPP.Data;
using eXpressAPP.Models;

namespace eXpressAPP.Controllers;

public class IzinController : Controller
{
    private readonly MongoDbContext _context;
    private readonly IWebHostEnvironment _env;

    public IzinController(MongoDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // Siswa - Daftar Izin
    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var siswa = await _context.Siswas
            .Find(s => s.UserId == userId)
            .FirstOrDefaultAsync();
        
        if (siswa == null) return RedirectToAction("Index", "Dashboard");

        var izins = await _context.Izins
            .Find(i => i.SiswaId == siswa.Id!)
            .SortByDescending(i => i.TanggalPengajuan)
            .ToListAsync();

        // Populate related data
        foreach (var izin in izins)
        {
            izin.JenisIzin = await _context.JenisIzins
                .Find(j => j.Id == izin.JenisIzinId)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(izin.VerifiedByGuruId))
            {
                izin.VerifiedByGuru = await _context.Gurus
                    .Find(g => g.Id == izin.VerifiedByGuruId)
                    .FirstOrDefaultAsync();

                if (izin.VerifiedByGuru != null)
                {
                    izin.VerifiedByGuru.User = await _context.Users
                        .Find(u => u.Id == izin.VerifiedByGuru.UserId)
                        .FirstOrDefaultAsync();
                }
            }
        }

        return View(izins);
    }

    // Siswa - Form Pengajuan Izin
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        ViewBag.JenisIzins = await _context.JenisIzins
            .Find(j => j.IsActive)
            .ToListAsync();
        
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Izin izin, IFormFile? fileBukti)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var siswa = await _context.Siswas
            .Find(s => s.UserId == userId)
            .FirstOrDefaultAsync();
        
        if (siswa == null) return RedirectToAction("Index", "Dashboard");

        izin.SiswaId = siswa.Id!;
        izin.Status = StatusIzin.Menunggu;
        izin.TanggalPengajuan = DateTime.Now;

        // Upload file bukti
        if (fileBukti != null && fileBukti.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "bukti");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{fileBukti.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await fileBukti.CopyToAsync(fileStream);
            }

            izin.FileBukti = uniqueFileName;
        }

        await _context.Izins.InsertOneAsync(izin);

        // Kirim notifikasi ke guru wali kelas
        var guru = await _context.Gurus
            .Find(g => g.WaliKelas == siswa.Kelas)
            .FirstOrDefaultAsync();

        if (guru != null)
        {
            siswa.User = await _context.Users
                .Find(u => u.Id == siswa.UserId)
                .FirstOrDefaultAsync();

            var notifikasi = new Notifikasi
            {
                UserId = guru.UserId,
                Judul = "Pengajuan Izin Baru",
                Pesan = $"Siswa {siswa.User?.FullName} mengajukan izin baru",
                IzinId = izin.Id
            };
            await _context.Notifikasis.InsertOneAsync(notifikasi);
        }

        TempData["Success"] = "Pengajuan izin berhasil dikirim!";
        return RedirectToAction("Index");
    }

    // Detail Izin
    public async Task<IActionResult> Detail(string id)
    {
        var izin = await _context.Izins
            .Find(i => i.Id == id)
            .FirstOrDefaultAsync();

        if (izin == null) return NotFound();

        // Populate related data
        izin.Siswa = await _context.Siswas
            .Find(s => s.Id == izin.SiswaId)
            .FirstOrDefaultAsync();

        if (izin.Siswa != null)
        {
            izin.Siswa.User = await _context.Users
                .Find(u => u.Id == izin.Siswa.UserId)
                .FirstOrDefaultAsync();
        }

        izin.JenisIzin = await _context.JenisIzins
            .Find(j => j.Id == izin.JenisIzinId)
            .FirstOrDefaultAsync();

        if (!string.IsNullOrEmpty(izin.VerifiedByGuruId))
        {
            izin.VerifiedByGuru = await _context.Gurus
                .Find(g => g.Id == izin.VerifiedByGuruId)
                .FirstOrDefaultAsync();

            if (izin.VerifiedByGuru != null)
            {
                izin.VerifiedByGuru.User = await _context.Users
                    .Find(u => u.Id == izin.VerifiedByGuru.UserId)
                    .FirstOrDefaultAsync();
            }
        }

        return View(izin);
    }
}
