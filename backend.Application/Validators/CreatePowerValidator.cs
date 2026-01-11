using backend.Application.DTOs;
using FluentValidation;

namespace backend.Application.Validators;

public class CreatePowerValidator : AbstractValidator<CreatePowerDto>
{
    public CreatePowerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("El nombre es requerido")
            .MaximumLength(50).WithMessage("Máximo 50 caracteres");

        RuleFor(x => x.HeroId)
            .GreaterThan(0).WithMessage("Debe seleccionar un héroe");
    }
}
