using System.ComponentModel.DataAnnotations;

namespace ProductManagement.DTOs
{
    public class CategoryRegisterDTO
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 100 characters")]
        public string Title { get; set; } = string.Empty;
    }
}
