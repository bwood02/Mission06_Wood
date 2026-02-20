using System.ComponentModel.DataAnnotations;

namespace Mission06_Wood.Models
{
    // represents the Categories table in the DB
    public class Category
    {
        [Key] 
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public string CategoryName { get; set; }

        // movies link to this Category via the CategoryId FK in the Movie table
    }
}
