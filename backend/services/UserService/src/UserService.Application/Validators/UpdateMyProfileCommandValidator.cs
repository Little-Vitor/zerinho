using FluentValidation;
using UserService.Application.Commands;

namespace UserService.Application.Validators;

public class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
{
    public UpdateMyProfileCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.AvatarUrl).MaximumLength(2048).When(x => x.AvatarUrl is not null);
    }
}
