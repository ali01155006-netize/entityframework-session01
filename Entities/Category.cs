using System.ComponentModel.DataAnnotations;

namespace ReadMoreBooks.Entities
{
    public class Category
    {


        [Key]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(50)]
    
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }


        public bool IsActive { get; set; }


        // التصنيف الواحد فيه كتب كتير
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}