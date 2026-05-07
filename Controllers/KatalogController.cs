using Cutbitfarm.Data;
using Cutbitfarm.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;

namespace Cutbitfarm.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KatalogController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public KatalogController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var products = _context.Products
            .OrderByDescending(p => p.CreatedAt)
            .ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                TempData["Error"] = "Gambar produk wajib diisi.";
                return RedirectToAction(nameof(Index));
            }

            var allowedExtensions = new[] {".jpg", ".jpeg", ".png"};
            var extension = Path.GetExtension(imageFile.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                TempData["Error"] = "Format gambar tidak valid. Hanya .jpg, .jpeg, .png yang diperbolehkan.";
                return RedirectToAction(nameof(Index));
            }
            
            if (imageFile.Length > 2 * 1024 * 1024)
            {
                TempData["Error"] = "Ukuran gambar maksimal 2MB.";
                return RedirectToAction(nameof(Index));
            }

            var uploadFolder = Path.Combine(_environment.WebRootPath, "uploads/products");

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
        
            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            product.ImageUrl = "/uploads/products/" + fileName;
            product.CreatedAt = DateTime.Now;

            _context.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Produk berhasil ditambahkan!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, IFormFile? imageFile)
        {
            var productDb = await _context.Products.FindAsync(product.Id);
            if (productDb == null)
            {
                TempData["Error"] = "Produk tidak ditemukan.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0 || string.IsNullOrWhiteSpace(product.Description))
            {
                TempData["Error"] = "Data produk tidak lengkap atau tidak valid.";
                return RedirectToAction(nameof(Index));
            }

            productDb.Name = product.Name;
            productDb.Description = product.Description;
            productDb.Price = product.Price;

            if (imageFile != null && imageFile.Length > 0)
            {
                var ext = Path.GetExtension(imageFile.FileName).ToLower();
                var allowed = new[] { ".jpg", ".jpeg", ".png" };

                if (!allowed.Contains(ext))
                {
                    TempData["Error"] = "Format gambar tidak valid.";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(productDb.ImageUrl))
                {
                    var oldPath = Path.Combine(
                        _environment.WebRootPath,
                        productDb.ImageUrl.TrimStart('/')
                    );

                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                var folder = Path.Combine(_environment.WebRootPath, "uploads/products");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + ext;
                var path = Path.Combine(folder, fileName);

                using var stream = new FileStream(path, FileMode.Create);
                await imageFile.CopyToAsync(stream);

                productDb.ImageUrl = "/uploads/products/" + fileName;
            }

            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Produk berhasil diperbarui!";
            
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                var imagePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    product.ImageUrl.TrimStart('/')
                );

                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Produk berhasil dihapus";
            return RedirectToAction(nameof(Index));
        }
    }
}
