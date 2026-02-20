using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Wood.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        // FK links this movie to a category in the Categories table (via the CategoryId)
        [Required(ErrorMessage = "Category is required")]
        [ForeignKey("Category")]
        public int? CategoryId { get; set; }

        // allows us to access the related Category object (EF Core auto-loads these details when needed)
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Year is required")]
        [Range(1888, 2999, ErrorMessage = "Year must be 1888 or later")]
        public int? Year { get; set; }

        public string? Director { get; set; }

        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; } = false;

        public string? LentTo { get; set; }

        [Required]
        public bool CopiedToPlex { get; set; } = false;

        [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters")]
        public string? Notes { get; set; }
    }
}
