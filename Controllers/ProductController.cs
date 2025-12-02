using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Data;
using ProductManagement.DTOs;
using ProductManagement.Services;

namespace ProductManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ProductService _service;

        public ProductController(AppDbContext context, ProductService service)
        {
            _context = context;
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] ProductRegisterDTO dto)
        {
            var response = await _service.CreateAsync(dto);

            return Ok(response);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update([FromBody] ProductRegisterDTO dto, int id)
        {
            var response = await _service.UpdateAsync(dto, id);

            return Ok(response);
        }
    }
}
