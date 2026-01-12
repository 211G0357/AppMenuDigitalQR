namespace AppMenuDigitalQR.Models.DTOs
{
    public interface IRecuperarPasswordDTO
    {
        public int IdUsuario { get; set; }
        public string NuevaContraseña { get; set; }
    }
}
