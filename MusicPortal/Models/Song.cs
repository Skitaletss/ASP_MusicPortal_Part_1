using System.ComponentModel.DataAnnotations;

namespace MusicPortal.Models
{
    public class Song
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "TitleRequired")]
        [StringLength(100, ErrorMessage = "TitleLength")]
        public string? Title { get; set; }

        [Required(ErrorMessage = "ArtistRequired")]
        [StringLength(100, ErrorMessage = "ArtistLength")]
        public string? Artist { get; set; }

        [Required(ErrorMessage = "FileNameRequired")]
        public string? FileName { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public int GenreId { get; set; }
        public virtual Genre? Genre { get; set; }

        public int UserId { get; set; }
        public virtual User? User { get; set; }
    }

    public class SongFilterModel
    {
        public string? SearchString { get; set; }
        public int? GenreId { get; set; }
        public string? Artist { get; set; }
        public string? SortOrder { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 6;
    }
}