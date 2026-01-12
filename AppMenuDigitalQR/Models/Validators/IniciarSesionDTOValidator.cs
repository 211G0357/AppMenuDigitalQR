using AppMenuDigitalQR.Models.DTOs;
using FluentValidation;

namespace AppMenuDigitalQR.Models.Validators
{
    public class IniciarSesionDTOValidator : AbstractValidator<IIniciarSesionDTO>
    {
        public IniciarSesionDTOValidator()
        {
            RuleFor(x => x.Correo).NotEmpty()
                .WithMessage("Debe escribir el correo electrónico.")
                .EmailAddress().WithMessage("Debe escribir una dirección de correo electrónico válida.");
            RuleFor(x => x.Contraseña).NotEmpty().WithMessage("Debe escribir una contraseña");
        }
    }
}
