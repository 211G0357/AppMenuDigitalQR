namespace AppMenuDigitalQR.Models.DTOs
{
    public interface IProductosDTO
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }
        public string NombreProducto { get; set; }
        public decimal Precio{ get; set; }
    }
}
