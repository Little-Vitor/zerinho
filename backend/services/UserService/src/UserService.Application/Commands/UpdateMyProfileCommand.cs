using MediatR;
using UserService.Application.DTOs;
using UserService.Domain.Services;

namespace UserService.Application.Commands;

public record UpdateMyProfileCommand(Guid UserId, string Name, string? AvatarUrl, string? PixKey) : IRequest<UserProfileDto>;

public class UserProfileNotFoundException : Exception
{
    public UserProfileNotFoundException() : base("Perfil de usuário não encontrado.") { }
}

public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, UserProfileDto>
{
    private readonly IUserProfileRepository _repository;

    public UpdateMyProfileCommandHandler(IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserProfileDto> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = await _repository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserProfileNotFoundException();

        profile.UpdateProfile(request.Name, request.AvatarUrl, request.PixKey);
        _repository.Update(profile);
        await _repository.SaveChangesAsync(cancellationToken);

        return new UserProfileDto(profile.Id, profile.Email, profile.Name, profile.AvatarUrl, profile.PixKey);
    }
}
