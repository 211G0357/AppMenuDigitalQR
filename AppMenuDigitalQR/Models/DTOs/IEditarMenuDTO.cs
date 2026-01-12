namespace AppMenuDigitalQR.Models.DTOs
{
    public interface IEditarMenuDTO
    {
        public int IdMenu { get; set; }
        public string NombreMenu { get; set; }
        public bool Activo { get; set; }
        public string? Categoria1 { get; set; }
        public string? Categoria2 { get; set; }
        public string? Categoria3 { get; set; }
        public string? Categoria4 { get; set; }
        public string? Categoria5 { get; set; }
    }
}
