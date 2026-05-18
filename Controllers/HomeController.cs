using Cutbitfarm.Data;
using Cutbitfarm.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Cutbitfarm.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult Edukatif()
        {

            return View();
        }

        [HttpGet]
        public IActionResult Karakteristik()
        {

            return View();
        }

        public IActionResult Perawatan()
        {
            return View();
        }

        public IActionResult Video()
        {
            var videos = _context.Videos.OrderBy(v => v.CreatedAt).ToList();
            return View(videos);
        }

        public IActionResult Products()
        {
            // var products = _context.Products.ToList();
            var products = _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
            
            return View(products);
        }

        public IActionResult Order(int? id) 
        {
            if (id == null)
            {
                return RedirectToAction("Products");
            }


            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        public IActionResult About()
        {
            return View();
        }
    }
}
