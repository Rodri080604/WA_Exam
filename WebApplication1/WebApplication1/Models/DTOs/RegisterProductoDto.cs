using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models.DTOs
{

    public class ProductoDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Codigo { get; set; } = string.Empty;

        public string DescripcionCorta { get; set; } = string.Empty;

        public int Precio { get; set; } = 0;

        public string Stock { get; set; } = string.Empty;
    }



    public class RegisterProductoDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Codigo { get; set; } = string.Empty;
        [Required]
        public string DescripcionCorta { get; set; } = string.Empty;
        [Required]
        public int Precio { get; set; } = 0;
        [Required]
        public string Stock { get; set; } = string.Empty;

    }
    public class UpdateProductoDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Codigo { get; set; } = string.Empty;
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string DescripcionCorta { get; set; } = string.Empty;
        [Required]
        public int Precio { get; set; } = 0;
        [Required]
        public string Stock { get; set; } = string.Empty;
        [Required]
        public int IdCategoria { get; set; }
    }
}
