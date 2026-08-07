using ExpenseService.Application.DTOs;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record ListCategoriesQuery(Guid TripId) : IRequest<IReadOnlyList<CategoryDto>>;

public class ListCategoriesQueryHandler : IRequestHandler<ListCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    private readonly ICategoryRepository _categoryRepository;

    public ListCategoriesQueryHandler(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IReadOnlyList<CategoryDto>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _categoryRepository.ListAvailableForTripAsync(request.TripId, cancellationToken);
        return categories.Select(c => new CategoryDto(c.Id, c.Name, c.Icon, c.Color, c.TripId, c.IsDefault)).ToList();
    }
}
