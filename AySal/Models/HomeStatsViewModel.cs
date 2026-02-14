using System;
using System.Collections.Generic;

namespace AySal.Models
{
    public class HomeStatsViewModel
    {
        public int TotalMovies { get; set; }
        public long TotalViews { get; set; }
        public double AvgRating { get; set; }
        public List<Movie> LatestMovies { get; set; } = new List<Movie>();
    }
}