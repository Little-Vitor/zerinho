using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record CreateCategoryCommand(
    Guid RequestingUserId,
    string BearerToken,
    Guid TripId,
    string Name,
    string Icon,
    string Color) : IRequest<CategoryDto>;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITripValidationService _tripValidationService;

    public CreateCategoryCommandHandler(ICategoryRepository categoryRepository, ITripValidationService tripValidationService)
    {
        _categoryRepository = categoryRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var category = new Category(request.Name, request.Icon, request.Color, request.TripId, isDefault: false);
        await _categoryRepository.AddAsync(category, cancellationToken);
        await _categoryRepository.SaveChangesAsync(cancellationToken);

        return new CategoryDto(category.Id, category.Name, category.Icon, category.Color, category.TripId, category.IsDefault);
    }
}
