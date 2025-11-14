namespace WebApplication1.Models
{
    public class Producto
    {
        public int Id { get; set; }


        public string Nombre { get; set; } = string.Empty;

        public string Codigo { get; set; } = string.Empty;


        public string DescripcionCorta { get; set; } = string.Empty;


        public int Precio { get; set; } = 0;

        
        public string Stock { get; set; } = string.Empty;


        public int IdCategoria { get; set; }


    }
}
