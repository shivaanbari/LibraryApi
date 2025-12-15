using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryApi.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookId { get; set; }


        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;


        [Required]
        [MaxLength(150)]
        public string Author { get; set; } = string.Empty;


        [Range(1500, 2100)]
        public int PublishedYear { get; set; }


        [MaxLength(100)]
        public string Genre { get; set; } = string.Empty;
    }
}
