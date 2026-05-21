using System.ComponentModel.DataAnnotations;

namespace FilmArchiveSystem.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Film adı zorunludur.")]
    [StringLength(200, ErrorMessage = "Film adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Film Adı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür zorunludur.")]
    [StringLength(100, ErrorMessage = "Tür en fazla 100 karakter olabilir.")]
    [Display(Name = "Tür")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yönetmen zorunludur.")]
    [StringLength(150, ErrorMessage = "Yönetmen adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Yönetmen")]
    public string Director { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yayın yılı zorunludur.")]
    [Range(1888, 2100, ErrorMessage = "Yayın yılı 1888 ile 2100 arasında olmalıdır.")]
    [Display(Name = "Yayın Yılı")]
    public int ReleaseYear { get; set; }

    [Required(ErrorMessage = "Puan zorunludur.")]
    [Range(0, 10, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
    [Display(Name = "Puan")]
    public double Rating { get; set; }

    [Display(Name = "Afiş Resmi URL")]
    [Url(ErrorMessage = "Geçerli bir URL giriniz.")]
    [StringLength(500)]
    public string? PosterUrl { get; set; }
}
