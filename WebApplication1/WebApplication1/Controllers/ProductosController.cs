using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.DTOs;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController: ControllerBase
    {
        private readonly ProductoService _productService;

        public ProductosController(Producto productService)
        {
            _productService = productService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterProductoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var producto = await _productService.RegisterProductoAsync(dto);
                return Ok(new ProductoDto
                {
                    Id = producto.Id,
                    Nombre = producto.Nombre,
                    Codigo = producto.Codigo
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
        

    }
}
