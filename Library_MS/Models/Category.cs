using System.ComponentModel.DataAnnotations;

namespace Library_MS.Models
{


    public class Category
    {
       
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        public string Name { get; set; }
        public List<Book> Books  { get; set; } = new List<Book>();
    }

}
