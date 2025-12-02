using ProductManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.DTOs
{
    public class ProductResponseDTO
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int StockQuantity { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
