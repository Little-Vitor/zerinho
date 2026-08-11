using MediatR;
using UserService.Application.DTOs;
using UserService.Domain.Services;

namespace UserService.Application.Queries;

public record GetUsersByIdsQuery(IReadOnlyCollection<Guid> UserIds) : IRequest<IReadOnlyList<UserProfileDto>>;

public class GetUsersByIdsQueryHandler : IRequestHandler<GetUsersByIdsQuery, IReadOnlyList<UserProfileDto>>
{
    private readonly IUserProfileRepository _repository;

    public GetUsersByIdsQueryHandler(IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<UserProfileDto>> Handle(GetUsersByIdsQuery request, CancellationToken cancellationToken)
    {
        if (request.UserIds.Count == 0)
        {
            return [];
        }

        var profiles = await _repository.GetByIdsAsync(request.UserIds, cancellationToken);

        return profiles
            .Select(p => new UserProfileDto(p.Id, p.Email, p.Name, p.AvatarUrl, p.PixKey))
            .ToList();
    }
}
