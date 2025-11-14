using WebApplication1.Models;
using WebApplication1.Models.DTOs;

namespace WebApplication1.Services
{
    public class ProductoServiceBase
    {

        public async Task<Producto> UpdateProductoAsync(UpdateProductoDto dto)
        {
            var producto = await _appDBContext.Productos.FirstOrDefaultAsync(u => u.Id == dto.Id)
                ?? throw new Exception("Producto no encontrado.");

            // Validar si el nuevo descripcionCorta ya existe (y no es el del usuario actual)
            if (producto.Codigo != dto.Codigo && await _appDBContext.Productos.AnyAsync(u => u.Codigo == dto.Codigo))
                throw new Exception("El email ya está registrado por otro usuario.");

            producto.Nombre = dto.Nombre;
            producto.Codigo = dto.Codigo;


        }
    }
}