using System.ComponentModel.DataAnnotations;

namespace EXPENSE_TRACKER.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(7)]
        public string HexColor { get; set; }

        [Required]
        public string UserId { get; set; }
    }
}


