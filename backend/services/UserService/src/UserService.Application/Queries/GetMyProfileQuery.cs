using MediatR;
using UserService.Application.Commands;
using UserService.Application.DTOs;
using UserService.Domain.Services;

namespace UserService.Application.Queries;

public record GetMyProfileQuery(Guid UserId) : IRequest<UserProfileDto>;

public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, UserProfileDto>
{
    private readonly IUserProfileRepository _repository;

    public GetMyProfileQueryHandler(IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserProfileDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await _repository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserProfileNotFoundException();

        return new UserProfileDto(profile.Id, profile.Email, profile.Name, profile.AvatarUrl, profile.PixKey);
    }
}
