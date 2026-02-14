using AySal.Data;
using AySal.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AySal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get featured movies
            var featuredMovies = await _context.Movies
                .Where(m => m.IsFeatured)
                .Take(4)
                .ToListAsync();

            // Calculate real statistics
            var totalMovies = await _context.Movies.CountAsync();
            var totalViews = await _context.Movies.SumAsync(m => (long)m.Views);
            var avgRating = await _context.Movies.AverageAsync(m => m.Rating);

            // Create ViewModel
            var stats = new HomeStatsViewModel
            {
                TotalMovies = totalMovies,
                TotalViews = totalViews,
                AvgRating = Math.Round(avgRating, 1)
            };

            ViewBag.Stats = stats;
            return View(featuredMovies);
        }

        public async Task<IActionResult> SalmaVision()
        {
            var movies = await _context.Movies
                .Where(m => m.Vision == Vision.SalmaVision)
                .OrderByDescending(m => m.Rating)
                .ToListAsync();

            ViewBag.CategoryName = "SalmaVision";
            ViewBag.CategoryDescription = "Des histoires d'amour touchantes et des romances inoubliables";
            return View("Category", movies);
        }

        public async Task<IActionResult> AymaneVision()
        {
            var movies = await _context.Movies
                .Where(m => m.Vision == Vision.AymaneVision)
                .OrderByDescending(m => m.Rating)
                .ToListAsync();

            ViewBag.CategoryName = "AymaneVision";
            ViewBag.CategoryDescription = "De l'action pure et des aventures palpitantes";
            return View("Category", movies);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}