using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using AppMenuDigitalQR.Repositories;
using FluentValidation;
using System.Text.RegularExpressions;

namespace AppMenuDigitalQR.Models.Validators
{
    public class RegistroDTOValidator : AbstractValidator<RegistroDTO>
    {
        private readonly IRepository<Usuarios> _repository;

        public RegistroDTOValidator(IRepository<Usuarios> repository)
        {
            _repository = repository;

            // Reglas para Nombre
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("Debe escribir el nombre del usuario.")
                .MaximumLength(50).WithMessage("Escriba un nombre de máximo 50 caracteres.");

            // Reglas para CorreoElectronico
            RuleFor(x => x.CorreoElectronico)
                .NotEmpty().WithMessage("Debe escribir el correo del usuario.")
                .MaximumLength(50).WithMessage("Escriba un correo de máximo 50 caracteres.")
                .EmailAddress().WithMessage("El formato del correo electrónico no es válido.")
                .Must(CorreoNoRepetido).WithMessage("El correo ya está registrado");

            //Reglas para Telefono
            RuleFor(x => x.Telefono)
                .NotEmpty().WithMessage("Debe escribir el teléfono del usuario.")
                .MaximumLength(15).WithMessage("Escriba un teléfono de máximo 15 caracteres.")
                .Matches(new Regex(@"^\+?[1-9]\d{1,14}$")).WithMessage("El formato del teléfono no es válido.");

        }

        private bool CorreoNoRepetido(string correo)
        {
            if (string.IsNullOrEmpty(correo) || _repository == null)
                return false;

            return !_repository.GetAll().Any(x => x.CorreoElectronico.ToLower() == correo.ToLower());
        }

    }
}
