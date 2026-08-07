using MediatR;
using UserService.Domain.Entities;
using UserService.Domain.Services;

namespace UserService.Application.Commands;

public record CreateProfileFromEventCommand(Guid UserId, string Email, string Name) : IRequest;

public class CreateProfileFromEventCommandHandler : IRequestHandler<CreateProfileFromEventCommand>
{
    private readonly IUserProfileRepository _repository;

    public CreateProfileFromEventCommandHandler(IUserProfileRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(CreateProfileFromEventCommand request, CancellationToken cancellationToken)
    {
        if (await _repository.ExistsAsync(request.UserId, cancellationToken))
        {
            return;
        }

        var profile = new UserProfile(request.UserId, request.Email, request.Name);
        await _repository.AddAsync(profile, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
