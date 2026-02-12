using System.ComponentModel.DataAnnotations;

namespace Mission06_Wood.Models
{
    public class Movie
    {
        [Key]
        public int MovieID { get; private set; }

        [Required(ErrorMessage = "Category is required")] // appears if the user tries to submit without filling in the category 
        public string Category { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Year is required")]
        public string Year { get; set; }

        [Required(ErrorMessage = "Director is required")]
        public string Director { get; set; }

        [Required(ErrorMessage = "Rating is required")]
        public string Rating { get; set; } 

        public bool Edited { get; set; } = false; // the 'false' sets the default value to false

        public string? LentTo { get; set; } // the '?' allows the string to be null

        [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters")]
        public string? Notes { get; set; }
    }
}
