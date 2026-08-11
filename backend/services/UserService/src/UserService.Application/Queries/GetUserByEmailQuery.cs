using MediatR;
using UserService.Application.DTOs;
using UserService.Domain.Services;

namespace UserService.Application.Queries;

public record GetUserByEmailQuery(string Email) : IRequest<UserProfileDto?>;

public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, UserProfileDto?>
{
    private readonly IUserProfileRepository _repository;

    public GetUserByEmailQueryHandler(IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserProfileDto?> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
    {
        var profile = await _repository.GetByEmailAsync(request.Email, cancellationToken);
        return profile is null ? null : new UserProfileDto(profile.Id, profile.Email, profile.Name, profile.AvatarUrl, profile.PixKey);
    }
}
