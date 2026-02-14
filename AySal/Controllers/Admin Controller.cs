using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AySal.Data;
using AySal.Models;
using Microsoft.AspNetCore.Authorization;

namespace AySal.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admin can access
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var viewModel = new AdminDashboardViewModel
            {
                TotalMovies = await _context.Movies.CountAsync(),
                ActiveUsers = 0, // You can implement this later
                TotalViews = await _context.Movies.SumAsync(m => (long)m.Views),
                RecentMovies = await _context.Movies
                    .OrderByDescending(m => m.AddedDate)
                    .Take(5)
                    .ToListAsync(),
                GenreStats = await _context.Movies
                    .GroupBy(m => m.MovieGenre)
                    .Select(g => new GenreStat
                    {
                        Genre = g.Key.ToString(),
                        Count = g.Count(),
                        TotalViews = g.Sum(m => (long)m.Views)
                    })
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Analytics()
        {
            // Advanced analytics
            var topMovies = await _context.Movies
                .OrderByDescending(m => m.Views)
                .Take(10)
                .ToListAsync();

            var monthlyStats = await _context.Movies
                .GroupBy(m => new { m.AddedDate.Year, m.AddedDate.Month })
                .Select(g => new MonthlyStat
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1),
                    MoviesAdded = g.Count(),
                    TotalViews = g.Sum(m => (long)m.Views)
                })
                .OrderBy(x => x.Month)
                .ToListAsync();

            ViewBag.TopMovies = topMovies;
            ViewBag.MonthlyStats = monthlyStats;

            return View();
        }
    }

    // Classes auxiliaires
    public class AdminDashboardViewModel
    {
        public int TotalMovies { get; set; }
        public int ActiveUsers { get; set; }
        public long TotalViews { get; set; }
        public List<Movie> RecentMovies { get; set; } = new List<Movie>();
        public List<GenreStat> GenreStats { get; set; } = new List<GenreStat>();
    }

    public class GenreStat
    {
        public string Genre { get; set; } = string.Empty;
        public int Count { get; set; }
        public long TotalViews { get; set; }
    }

    public class MonthlyStat
    {
        public DateTime Month { get; set; }
        public int MoviesAdded { get; set; }
        public long TotalViews { get; set; }
    }
}