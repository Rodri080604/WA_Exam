using System.Security.Cryptography;
using System.Text;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.DTOs;

namespace WebApplication1.Services
{
    public class ProductoService
    {
        private readonly AppDBContext _appDBContext;

        public ProductoService(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }

        public async Task<Producto> RegisterUserAsync(RegisterProductoDto dto)
        {

            // Validar si el si ya existe
            if (await _appDBContext.Productos.AnyAsync(u => u.Codigo == dto.Codigo))
                throw new Exception("El codigo ya está registrado.");

            // Crear producto con descripcion y precio
            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Codigo= dto.Codigo,
                Precio = dto.Precio
            };

            _appDBContext.Productos.Add(producto);
            await _appDBContext.SaveChangesAsync();
            return producto;
        }
        public async Task<List<Producto>> Obtener()
        {
            return await _appDBContext.Productos
                .Select(u => new Producto
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    DescripcionCorta = u.DescripcionCorta,
                    Precio = u.Precio,
                    Stock = u.Stock
                })
                .ToListAsync();
        }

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

        
        public async Task DeleteProductoAsync(int id)
        {
            var producto = await _appDBContext.Productos.FirstOrDefaultAsync(u => u.Id == id)
                ?? throw new Exception("Producto no encontrado.");

            _appDBContext.Productos.Remove(producto);
            await _appDBContext.SaveChangesAsync();
        }

        internal async Task RegisterProductoAsync(RegisterProductoDto dto)
        {
            throw new NotImplementedException();
        }

        public static implicit operator ProductoService(Producto v)
        {
            throw new NotImplementedException();
        }
    }
}
