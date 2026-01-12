namespace AppMenuDigitalQR.Services
{
    public interface IEmailService
    {
        Task EnviarCredencialesAsync(string correo, string nombre, string password);
    }
}
