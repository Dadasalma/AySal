using AySal.Models;
using Microsoft.EntityFrameworkCore;

namespace AySal.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Movies.Any())
            {
                return;
            }

            // ========== FILMS SalmaVision (Romance/Drama) ==========
            var salmaMovies = new[]
            {
                new Movie
                {
                    Title = "Pride & Prejudice",
                    Director = "Joe Wright",
                    Year = 2005,
                    MovieGenre = MovieGenre.Romance, // CORRECT : MovieGenre, pas Genre
                    Description = "Sparks fly when spirited Elizabeth Bennet meets single, rich, and proud Mr. Darcy.",
                    Duration = 129, // CORRECT : int, pas string
                    BoxOffice = 121000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.8,
                    Views = 1250000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/pride.jpg"
                },
                new Movie
                {
                    Title = "Titanic",
                    Director = "James Cameron",
                    Year = 1997,
                    MovieGenre = MovieGenre.Romance,
                    Description = "A seventeen-year-old aristocrat falls in love with a kind but poor artist aboard the luxurious, ill-fated R.M.S. Titanic.",
                    Duration = 194,
                    BoxOffice = 2200000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.9,
                    Views = 3500000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/titanic.jpg"
                },
                new Movie
                {
                    Title = "The Notebook",
                    Director = "Nick Cassavetes",
                    Year = 2004,
                    MovieGenre = MovieGenre.Romance,
                    Description = "A poor yet passionate young man falls in love with a rich young woman.",
                    Duration = 123,
                    BoxOffice = 116000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.8,
                    Views = 980000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/notebook.jpg"
                },
                new Movie
                {
                    Title = "La La Land",
                    Director = "Damien Chazelle",
                    Year = 2016,
                    MovieGenre = MovieGenre.Romance,
                    Description = "While navigating their careers in Los Angeles, a pianist and an actress fall in love.",
                    Duration = 128,
                    BoxOffice = 446000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.0,
                    Views = 890000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/lalaland.jpg"
                },
                new Movie
                {
                    Title = "Before Sunrise",
                    Director = "Richard Linklater",
                    Year = 1995,
                    MovieGenre = MovieGenre.Romance,
                    Description = "A young man and woman meet on a train in Europe and wind up spending one evening together in Vienna.",
                    Duration = 101,
                    BoxOffice = 5600000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.1,
                    Views = 450000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/sunrise.jpg"
                },
                new Movie
                {
                    Title = "A Star Is Born",
                    Director = "Bradley Cooper",
                    Year = 2018,
                    MovieGenre = MovieGenre.Drama,
                    Description = "A musician helps a young singer find fame as age and alcoholism send his own career into a downward spiral.",
                    Duration = 136,
                    BoxOffice = 436000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.6,
                    Views = 760000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/starisborn.jpg"
                },
                new Movie
                {
                    Title = "Eternal Sunshine of the Spotless Mind",
                    Director = "Michel Gondry",
                    Year = 2004,
                    MovieGenre = MovieGenre.Romance,
                    Description = "When their relationship turns sour, a couple undergoes a medical procedure to have each other erased from their memories.",
                    Duration = 108,
                    BoxOffice = 74000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.3,
                    Views = 680000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/eternalsunshine.jpg"
                },
                new Movie
                {
                    Title = "Call Me By Your Name",
                    Director = "Luca Guadagnino",
                    Year = 2017,
                    MovieGenre = MovieGenre.Romance,
                    Description = "In 1980s Italy, romance blossoms between a seventeen-year-old student and the older man hired as his father's research assistant.",
                    Duration = 132,
                    BoxOffice = 42000000,
                    Vision = Vision.SalmaVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.9,
                    Views = 520000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/callme.jpg"
                }
            };

            // ========== FILMS AymaneVision (Action) ==========
            var aymaneMovies = new[]
            {
                new Movie
                {
                    Title = "Inception",
                    Director = "Christopher Nolan",
                    Year = 2010,
                    MovieGenre = MovieGenre.Action,
                    Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
                    Duration = 148,
                    BoxOffice = 836800000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.8,
                    Views = 2400000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/inception.jpg"
                },
                new Movie
                {
                    Title = "John Wick",
                    Director = "Chad Stahelski",
                    Year = 2014,
                    MovieGenre = MovieGenre.Action,
                    Description = "An ex-hitman comes out of retirement to track down the gangsters who killed his dog and stole his car.",
                    Duration = 101,
                    BoxOffice = 88000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.4,
                    Views = 1850000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/johnwick.jpg"
                },
                new Movie
                {
                    Title = "Mad Max: Fury Road",
                    Director = "George Miller",
                    Year = 2015,
                    MovieGenre = MovieGenre.Action,
                    Description = "In a post-apocalyptic wasteland, a woman rebels against a tyrannical ruler in search for her homeland with the aid of a group of female prisoners.",
                    Duration = 120,
                    BoxOffice = 375000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.1,
                    Views = 1650000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/madmax.jpg"
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    Director = "Christopher Nolan",
                    Year = 2008,
                    MovieGenre = MovieGenre.Action,
                    Description = "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests.",
                    Duration = 152,
                    BoxOffice = 1006000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 9.0,
                    Views = 3100000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/darkknight.jpg"
                },
                new Movie
                {
                    Title = "Mission: Impossible - Fallout",
                    Director = "Christopher McQuarrie",
                    Year = 2018,
                    MovieGenre = MovieGenre.Action,
                    Description = "Ethan Hunt and his IMF team, along with some familiar allies, race against time after a mission gone wrong.",
                    Duration = 147,
                    BoxOffice = 791000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 7.7,
                    Views = 1450000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/missionimpossible.jpg"
                },
                new Movie
                {
                    Title = "Avengers: Endgame",
                    Director = "Anthony Russo, Joe Russo",
                    Year = 2019,
                    MovieGenre = MovieGenre.Action,
                    Description = "After the devastating events of Avengers: Infinity War, the Avengers assemble once more in order to reverse Thanos' actions.",
                    Duration = 181,
                    BoxOffice = 2798000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.4,
                    Views = 4200000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/endgame.jpg"
                },
                new Movie
                {
                    Title = "Die Hard",
                    Director = "John McTiernan",
                    Year = 1988,
                    MovieGenre = MovieGenre.Action,
                    Description = "A New York City police officer tries to save his wife and several others taken hostage by German terrorists.",
                    Duration = 132,
                    BoxOffice = 141000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.2,
                    Views = 980000,
                    IsFeatured = false,
                    ImagePath = "/images/movies/diehard.jpg"
                },
                new Movie
                {
                    Title = "The Matrix",
                    Director = "The Wachowskis",
                    Year = 1999,
                    MovieGenre = MovieGenre.Action,
                    Description = "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.",
                    Duration = 136,
                    BoxOffice = 465000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.7,
                    Views = 2100000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/matrix.jpg"
                },
                new Movie
                {
                    Title = "Gladiator",
                    Director = "Ridley Scott",
                    Year = 2000,
                    MovieGenre = MovieGenre.Action,
                    Description = "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family and sent him into slavery.",
                    Duration = 155,
                    BoxOffice = 460000000,
                    Vision = Vision.AymaneVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.5,
                    Views = 1750000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/gladiator.jpg"
                }
            };

            // ========== FILMS DualVision ==========
            var dualMovies = new[]
            {
                new Movie
                {
                    Title = "The Shawshank Redemption",
                    Director = "Frank Darabont",
                    Year = 1994,
                    MovieGenre = MovieGenre.Drama,
                    Description = "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency.",
                    Duration = 142,
                    BoxOffice = 59000000,
                    Vision = Vision.DualVision,
                    AddedDate = DateTime.Now,
                    Rating = 9.3,
                    Views = 2800000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/shawshank.jpg"
                },
                new Movie
                {
                    Title = "Forrest Gump",
                    Director = "Robert Zemeckis",
                    Year = 1994,
                    MovieGenre = MovieGenre.Drama,
                    Description = "The presidencies of Kennedy and Johnson, the Vietnam War, the Watergate scandal and other historical events unfold.",
                    Duration = 142,
                    BoxOffice = 678000000,
                    Vision = Vision.DualVision,
                    AddedDate = DateTime.Now,
                    Rating = 8.8,
                    Views = 1950000,
                    IsFeatured = true,
                    ImagePath = "/images/movies/forrestgump.jpg"
                }
            };

            context.Movies.AddRange(salmaMovies);
            context.Movies.AddRange(aymaneMovies);
            context.Movies.AddRange(dualMovies);
            context.SaveChanges();
        }
    }
}