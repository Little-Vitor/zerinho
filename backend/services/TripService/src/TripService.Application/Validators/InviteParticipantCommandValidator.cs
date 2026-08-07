using FluentValidation;
using TripService.Application.Commands;

namespace TripService.Application.Validators;

public class InviteParticipantCommandValidator : AbstractValidator<InviteParticipantCommand>
{
    public InviteParticipantCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
