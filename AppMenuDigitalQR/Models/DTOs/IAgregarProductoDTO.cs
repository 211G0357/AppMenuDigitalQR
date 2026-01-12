namespace AppMenuDigitalQR.Models.DTOs
{
    public interface IAgregarProductoDTO
    {
        public int IdCategoria { get; set; }
        public string NombreProducto { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public string ImagenUrl { get; set; }
    }
}
