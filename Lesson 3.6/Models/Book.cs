using System.ComponentModel.DataAnnotations;

namespace Lesson_3._6.Models
{
    public class Book
    {
        [Required(ErrorMessage = "Không được để trống")]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }
    }
}
