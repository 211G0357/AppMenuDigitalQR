using System.Net;
using System.Net.Mail;

namespace AppMenuDigitalQR.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarCredencialesAsync(string correo, string nombre, string password)
        {
            var smtp = new SmtpClient
            {
                Host = _configuration["Email:Smtp"],
                Port = int.Parse(_configuration["Email:Port"]!),
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    _configuration["Email:Usuario"],
                    _configuration["Email:Password"]
                )
            };

            var mensaje = new MailMessage
            {
                From = new MailAddress(_configuration["Email:Usuario"]!, "App Menu Digital"),
                Subject = " Tu restaurante ya está activo – App Menu Digital",
                IsBodyHtml = true,
                Body = $@"
<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
</head>
<body style='margin:0; padding:0; background-color:#f4f6f8; font-family: Arial, sans-serif;'>

<table width='100%' cellpadding='0' cellspacing='0'>
    <tr>
        <td align='center' style='padding:30px 0;'>

            <table width='600' cellpadding='0' cellspacing='0'
                   style='background:#ffffff; border-radius:12px; box-shadow:0 4px 12px rgba(0,0,0,0.1); overflow:hidden;'>

                <!-- Header -->
                <tr>
                    <td style='background:#8B0000; padding:22px; text-align:center;'>
                        <h1 style='color:#ffffff; margin:0;'>🍽️ App Menu Digital</h1>
                        <p style='color:#ffeaea; margin:5px 0 0;'>Tu menú digital con código QR</p>
                    </td>
                </tr>

                <!-- Body -->
                <tr>
                    <td style='padding:32px; color:#333333;'>
                        <h2 style='margin-top:0;'>¡Bienvenido, {nombre}! </h2>

                        <p>
                            Nos complace informarte que <strong>tu restaurante ya está activo</strong> en
                            <strong>App Menu Digital</strong>.
                        </p>

                        <p>
                            A partir de ahora podrás mostrar tu menú a tus clientes mediante un
                            <strong>código QR</strong>, sin contacto y de forma moderna.
                        </p>

                        <hr style='border:none; border-top:1px solid #e0e0e0; margin:25px 0;'>

                        <h3> Datos de acceso</h3>

                        <p><strong>Correo:</strong> {correo}</p>
                        <p><strong>Contraseña:</strong> {password}</p>

                        <p style='margin-top:20px;'>
                            Te recomendamos cambiar tu contraseña al iniciar sesión por primera vez.
                        </p>

                        <div style='text-align:center; margin:35px 0;'>
                            <a href='https://tusitio.com/login'
                               style='background:#8B0000; color:#ffffff; text-decoration:none;
                                      padding:14px 34px; border-radius:8px; font-weight:bold;'>
                                Administrar mi menú
                            </a>
                        </div>

                        <p style='font-size:14px; color:#666666;'>
                            ¡Empieza hoy mismo a digitalizar tu restaurante y brindar una mejor experiencia a tus clientes!
                        </p>
                    </td>
                </tr>

                <!-- Footer -->
                <tr>
                    <td style='background:#f6f6f6; padding:15px; text-align:center;
                               font-size:12px; color:#777777;'>
                        © {DateTime.Now.Year} App Menu Digital · Diseñado para restaurantes
                    </td>
                </tr>

            </table>

        </td>
    </tr>
</table>

</body>
</html>"
            };


            mensaje.To.Add(correo);

            await smtp.SendMailAsync(mensaje);
        }
    }
}
