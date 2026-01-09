using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using eXpressAPP.Data;
using eXpressAPP.Models;

namespace eXpressAPP.Controllers;

public class AdminController : Controller
{
    private readonly MongoDbContext _context;

    public AdminController(MongoDbContext context)
    {
        _context = context;
    }

    // Admin - Kelola Data
    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var role = (UserRole)HttpContext.Session.GetInt32("Role")!;
        if (role != UserRole.Admin) return RedirectToAction("Index", "Dashboard");

        ViewBag.TotalSiswa = await _context.Siswas.CountDocumentsAsync(_ => true);
        ViewBag.TotalGuru = await _context.Gurus.CountDocumentsAsync(_ => true);
        ViewBag.TotalJenisIzin = await _context.JenisIzins.CountDocumentsAsync(_ => true);
        ViewBag.TotalIzin = await _context.Izins.CountDocumentsAsync(_ => true);
        ViewBag.IzinMenunggu = await _context.Izins.CountDocumentsAsync(i => i.Status == StatusIzin.Menunggu);
        ViewBag.IzinDisetujui = await _context.Izins.CountDocumentsAsync(i => i.Status == StatusIzin.Disetujui);
        ViewBag.IzinDitolak = await _context.Izins.CountDocumentsAsync(i => i.Status == StatusIzin.Ditolak);

        // Get recent izins
        var recentIzins = await _context.Izins
            .Find(_ => true)
            .SortByDescending(i => i.TanggalPengajuan)
            .Limit(5)
            .ToListAsync();

        foreach (var izin in recentIzins)
        {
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
        }

        ViewBag.RecentIzins = recentIzins;

        // Get izin statistics by jenis
        var allIzins = await _context.Izins.Find(_ => true).ToListAsync();
        var jenisIzins = await _context.JenisIzins.Find(_ => true).ToListAsync();
        
        var izinByJenis = jenisIzins.Select(j => new
        {
            Nama = j.Nama,
            Count = allIzins.Count(i => i.JenisIzinId == j.Id)
        }).ToList();

        ViewBag.IzinByJenis = izinByJenis;

        return View();
    }

    // Admin - Laporan
    public async Task<IActionResult> Laporan(string? filter, DateTime? startDate, DateTime? endDate)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var role = (UserRole)HttpContext.Session.GetInt32("Role")!;
        if (role != UserRole.Admin) return RedirectToAction("Index", "Dashboard");

        // Build filter
        var filterBuilder = Builders<Izin>.Filter;
        var filters = new List<FilterDefinition<Izin>>();

        if (startDate.HasValue)
        {
            filters.Add(filterBuilder.Gte(i => i.TanggalPengajuan, startDate.Value));
        }

        if (endDate.HasValue)
        {
            filters.Add(filterBuilder.Lte(i => i.TanggalPengajuan, endDate.Value.AddDays(1)));
        }

        if (!string.IsNullOrEmpty(filter))
        {
            if (Enum.TryParse<StatusIzin>(filter, out var status))
            {
                filters.Add(filterBuilder.Eq(i => i.Status, status));
            }
        }

        var finalFilter = filters.Count > 0 
            ? filterBuilder.And(filters) 
            : filterBuilder.Empty;

        var izins = await _context.Izins
            .Find(finalFilter)
            .SortByDescending(i => i.TanggalPengajuan)
            .ToListAsync();

        // Populate related data
        foreach (var izin in izins)
        {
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
        }

        ViewBag.Filter = filter;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        ViewBag.TotalIzin = izins.Count;
        ViewBag.TotalMenunggu = izins.Count(i => i.Status == StatusIzin.Menunggu);
        ViewBag.TotalDisetujui = izins.Count(i => i.Status == StatusIzin.Disetujui);
        ViewBag.TotalDitolak = izins.Count(i => i.Status == StatusIzin.Ditolak);

        return View(izins);
    }

    // Admin - Kelola Siswa
    public async Task<IActionResult> Siswa()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var role = (UserRole)HttpContext.Session.GetInt32("Role")!;
        if (role != UserRole.Admin) return RedirectToAction("Index", "Dashboard");

        var siswas = await _context.Siswas.Find(_ => true).ToListAsync();

        foreach (var siswa in siswas)
        {
            siswa.User = await _context.Users
                .Find(u => u.Id == siswa.UserId)
                .FirstOrDefaultAsync();
        }

        return View(siswas);
    }

    // Admin - Kelola Guru
    public async Task<IActionResult> Guru()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var role = (UserRole)HttpContext.Session.GetInt32("Role")!;
        if (role != UserRole.Admin) return RedirectToAction("Index", "Dashboard");

        var gurus = await _context.Gurus.Find(_ => true).ToListAsync();

        foreach (var guru in gurus)
        {
            guru.User = await _context.Users
                .Find(u => u.Id == guru.UserId)
                .FirstOrDefaultAsync();
        }

        return View(gurus);
    }

    // Admin - Kelola Jenis Izin
    public async Task<IActionResult> JenisIzin()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null) return RedirectToAction("Login", "Auth");

        var role = (UserRole)HttpContext.Session.GetInt32("Role")!;
        if (role != UserRole.Admin) return RedirectToAction("Index", "Dashboard");

        var jenisIzins = await _context.JenisIzins.Find(_ => true).ToListAsync();

        return View(jenisIzins);
    }
}
