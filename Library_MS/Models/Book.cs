using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Library_MS.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(200, ErrorMessage = "Book title cannot exceed 200 characters.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
        public string Author { get; set; }

        public string? ImageUrl { get; set; }

        public Status Status { get; set; }
        [Required(ErrorMessage =(" stock is required"))]
        [Range(0, int.MaxValue, ErrorMessage = "Stock must be a non-negative number.")]
        public int Stock { get; set; }
        [Required(ErrorMessage = ("Price is required"))]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public double Price { get; set; }

        [Required(ErrorMessage = "Publish date is required.")]
        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }

        public int CategoryId { get; set; }

        [ValidateNever]
        public virtual Category Category { get; set; }
    }

    public enum Status
    {
        available = 0,
        outOfStock = 1
    }
}
