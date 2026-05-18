using Cutbitfarm.Data;
using Cutbitfarm.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Cutbitfarm.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VideoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VideoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var videos = _context.Videos.OrderBy(v => v.CreatedAt).ToList();
            return View(videos);
        }

        private string ConvertToEmbedUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return url;

            if (url.Contains("youtube.com/watch?v="))
            {
                var videoId = url.Split("v=")[1].Split("&")[0];
                return $"https://www.youtube.com/embed/{videoId}";
            }
            if (url.Contains("youtu.be/"))
            {
                var videoId = url.Split("youtu.be/")[1].Split("?")[0];
                return $"https://www.youtube.com/embed/{videoId}";
            }
            return url;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Video video)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Pastikan semua data video terisi dengan benar.";
                return RedirectToAction(nameof(Index));
            }

            video.EmbedUrl = ConvertToEmbedUrl(video.EmbedUrl);
            video.CreatedAt = DateTime.Now;
            _context.Add(video);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Video edukasi berhasil ditambahkan!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Video video)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Pastikan semua data video terisi dengan benar.";
                return RedirectToAction(nameof(Index));
            }

            var videoDb = await _context.Videos.FindAsync(video.Id);
            if (videoDb == null)
            {
                TempData["Error"] = "Video tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            videoDb.Title = video.Title;
            videoDb.Description = video.Description;
            videoDb.EmbedUrl = ConvertToEmbedUrl(video.EmbedUrl);

            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Video edukasi berhasil diperbarui!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var video = await _context.Videos.FindAsync(id);
            if (video == null)
            {
                TempData["Error"] = "Video tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Video edukasi berhasil dihapus.";
            return RedirectToAction(nameof(Index));
        }
    }
}
