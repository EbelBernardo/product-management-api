using AutoMapper;
using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Models;

namespace ProductManagement.Services
{
    public class CategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _map;

        public CategoryService(AppDbContext context, IMapper map)
        {
            _context = context;
            _map = map;
        }

        public async Task<ApiResponse<CategoryResponseDTO>> CreateAsync(CategoryRegisterDTO dto)
        {
            var cat = _map.Map<Category>(dto);

            var response = _context.Categories.Add(cat);
            await _context.SaveChangesAsync();

            return new ApiResponse<CategoryResponseDTO>
            {
                Success = true,
                Message = "Category created successfully",
                Data = _map.Map<CategoryResponseDTO>(response)
            };
        }
    }
}
