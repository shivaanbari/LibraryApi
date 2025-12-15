using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models.DTOs
{
    public class UpdateBookDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;


        [Required]
        [MaxLength(150)]
        public string Author { get; set; } = string.Empty;


        public int PublishedYear { get; set; }


        public string Genre { get; set; } = string.Empty;
    }
}
