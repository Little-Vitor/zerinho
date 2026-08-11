using MediatR;
using UserService.Application.DTOs;
using UserService.Domain.Services;

namespace UserService.Application.Queries;

public record GetUsersByEmailsQuery(IReadOnlyCollection<string> Emails) : IRequest<IReadOnlyList<UserProfileDto>>;

public class GetUsersByEmailsQueryHandler : IRequestHandler<GetUsersByEmailsQuery, IReadOnlyList<UserProfileDto>>
{
    private readonly IUserProfileRepository _repository;

    public GetUsersByEmailsQueryHandler(IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<UserProfileDto>> Handle(GetUsersByEmailsQuery request, CancellationToken cancellationToken)
    {
        if (request.Emails.Count == 0)
        {
            return [];
        }

        var profiles = await _repository.GetByEmailsAsync(request.Emails, cancellationToken);

        return profiles
            .Select(p => new UserProfileDto(p.Id, p.Email, p.Name, p.AvatarUrl, p.PixKey))
            .ToList();
    }
}
