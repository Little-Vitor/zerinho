using ExpenseService.Application.Commands;
using FluentValidation;

namespace ExpenseService.Application.Validators;

public class UpdateExpenseCommandValidator : AbstractValidator<UpdateExpenseCommand>
{
    public UpdateExpenseCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.ParticipantUserIds).NotEmpty();
    }
}
