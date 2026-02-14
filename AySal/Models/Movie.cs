using System.ComponentModel.DataAnnotations;

namespace AySal.Models
{
    public enum MovieGenre
    {
        Romance = 0,
        Action = 1,
        Comedy = 2,
        Drama = 3,
        SciFi = 4,
        Horror = 5,
        Thriller = 6,
        Fantasy = 7
    }

    // GARDER Vision (pas VisionType)
    public enum Vision
    {
        SalmaVision = 0,    // CORRECT
        AymaneVision = 1,   // CORRECT
        DualVision = 2      // CORRECT
    }

    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [Display(Name = "Titre")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'année est requise")]
        [Display(Name = "Année")]
        public int Year { get; set; }

        [Required(ErrorMessage = "La note est requise")]
        [Range(0.0, 10.0, ErrorMessage = "La note doit être entre 0 et 10")]
        [Display(Name = "Note")]
        public double Rating { get; set; }

        [Required(ErrorMessage = "La description est requise")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Genre")]
        public MovieGenre MovieGenre { get; set; }

        // GARDER Vision (pas VisionType)
        [Display(Name = "Type de vision")]
        public Vision Vision { get; set; }

        [Required(ErrorMessage = "Le réalisateur est requis")]
        [Display(Name = "Réalisateur")]
        public string Director { get; set; } = string.Empty;

        [Display(Name = "Chemin de l'image")]
        public string ImagePath { get; set; } = string.Empty;

        [Display(Name = "Date d'ajout")]
        public DateTime AddedDate { get; set; }

        [Display(Name = "Vues")]
        public int Views { get; set; }

        [Display(Name = "En vedette")]
        public bool IsFeatured { get; set; }

        [Display(Name = "Box Office ($)")]
        public decimal BoxOffice { get; set; }

        [Display(Name = "Durée (minutes)")]
        public int Duration { get; set; }

        public Movie()
        {
            AddedDate = DateTime.Now;
            Views = 0;
            IsFeatured = false;
        }
    }
}