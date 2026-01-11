using backend.Application.DTOs;
using FluentValidation;

namespace backend.Application.Validators;

public class UpdatePowerValidator : AbstractValidator<CreatePowerDto>
{
    public UpdatePowerValidator()
    {
        Include(new CreatePowerValidator());
    }
}
