using AutoMapper;
using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Models;

namespace ProductManagement.Services
{
    public class ProductService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _map;

        public ProductService(AppDbContext context, IMapper map)
        {
            _context = context;
            _map = map;
        }

        public async Task<ApiResponse<ProductResponseDTO>> CreateAsync(ProductRegisterDTO dto)
        {
            var product = _map.Map<Product>(dto);

            var response = _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ApiResponse<ProductResponseDTO>
            {
                Success = true,
                Message = "Product created successfully",
                Data = _map.Map<ProductResponseDTO>(response)
            };
        }

        public async Task<ApiResponse<ProductResponseDTO>> UpdateAsync(ProductRegisterDTO dto, int id)
        {
            var exists = 
        }

        public async Task<ApiResponse<ProductRegisterDTO>> GetAsync(int id)
        {
            var exists = await _context.Products.FindAsync(id);
            return exists
        }
    }
}
