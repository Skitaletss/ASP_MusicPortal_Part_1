using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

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

        public static Expression<Func<Song, object>> GetSortExpression(string sortOrder)
        {
            return sortOrder?.ToLower() switch
            {
                "title_desc" => s => s.Title ?? "",
                "artist_asc" => s => s.Artist ?? "",
                "artist_desc" => s => s.Artist ?? "",
                "genre_asc" => s => s.Genre != null ? s.Genre.Name : "",
                "genre_desc" => s => s.Genre != null ? s.Genre.Name : "",
                "date_asc" => s => s.UploadDate,
                "date_desc" => s => s.UploadDate,
                _ => s => s.Title ?? "" 
            };
        }

        public static bool IsSortDescending(string sortOrder)
        {
            return sortOrder?.ToLower() switch
            {
                "title_desc" => true,
                "artist_desc" => true,
                "genre_desc" => true,
                "date_desc" => true,
                _ => false
            };
        }

        public static string GetNextSortOrder(string currentSortOrder, string sortBy)
        {
            if (currentSortOrder == $"{sortBy}_asc")
                return $"{sortBy}_desc";
            else
                return $"{sortBy}_asc";
        }
    }
}