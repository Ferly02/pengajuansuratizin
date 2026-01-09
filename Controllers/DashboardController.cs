using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using eXpressAPP.Data;
using eXpressAPP.Models;

namespace eXpressAPP.Controllers;

public class DashboardController : Controller
{
    private readonly MongoDbContext _context;

    public DashboardController(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (userId == null)
        {
            return RedirectToAction("Login", "Auth");
        }

        var role = (UserRole)HttpContext.Session.GetInt32("Role")!;

        ViewBag.Role = role;
        ViewBag.FullName = HttpContext.Session.GetString("FullName");

        if (role == UserRole.Siswa)
        {
            var siswa = await _context.Siswas
                .Find(s => s.UserId == userId)
                .FirstOrDefaultAsync();

            if (siswa != null)
            {
                var izins = await _context.Izins
                    .Find(i => i.SiswaId == siswa.Id!)
                    .ToListAsync();

                ViewBag.TotalIzin = izins.Count;
                ViewBag.IzinMenunggu = izins.Count(i => i.Status == StatusIzin.Menunggu);
                ViewBag.IzinDisetujui = izins.Count(i => i.Status == StatusIzin.Disetujui);
                ViewBag.IzinDitolak = izins.Count(i => i.Status == StatusIzin.Ditolak);
            }
        }
        else if (role == UserRole.Guru)
        {
            var guru = await _context.Gurus
                .Find(g => g.UserId == userId)
                .FirstOrDefaultAsync();

            if (guru != null)
            {
                var siswasInClass = await _context.Siswas
                    .Find(s => s.Kelas == guru.WaliKelas)
                    .ToListAsync();

                var siswaIds = siswasInClass.Select(s => s.Id!).ToList();
                var izinMenunggu = await _context.Izins
                    .Find(i => siswaIds.Contains(i.SiswaId) && i.Status == StatusIzin.Menunggu)
                    .CountDocumentsAsync();

                ViewBag.IzinMenunggu = izinMenunggu;
                ViewBag.WaliKelas = guru.WaliKelas;
                ViewBag.HasGuruData = true;
            }
            else
            {
                // Guru data not found
                ViewBag.IzinMenunggu = 0;
                ViewBag.WaliKelas = "Data tidak ditemukan";
                ViewBag.HasGuruData = false;
                ViewBag.ErrorMessage = "Data guru Anda belum lengkap. Silakan hubungi administrator atau jalankan script perbaikan.";
            }
        }
        else if (role == UserRole.Admin)
        {
            ViewBag.TotalSiswa = await _context.Siswas.CountDocumentsAsync(_ => true);
            ViewBag.TotalGuru = await _context.Gurus.CountDocumentsAsync(_ => true);
            ViewBag.TotalIzin = await _context.Izins.CountDocumentsAsync(_ => true);
            ViewBag.IzinMenunggu = await _context.Izins.CountDocumentsAsync(i => i.Status == StatusIzin.Menunggu);
        }

        return View();
    }
}
