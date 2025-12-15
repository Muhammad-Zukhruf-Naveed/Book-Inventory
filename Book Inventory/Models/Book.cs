using System.ComponentModel.DataAnnotations;

namespace Book_Inventory.Models
{
    public class Book
    {
        [Required]
        [Key]
        public int BookId { get; set; }

        [Required]
        public string? BookTitle { get; set; }

    }
}
