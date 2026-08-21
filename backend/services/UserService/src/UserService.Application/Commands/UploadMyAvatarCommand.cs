using MediatR;
using UserService.Application.DTOs;
using UserService.Application.Interfaces;
using UserService.Domain.Services;

namespace UserService.Application.Commands;

public record UploadMyAvatarCommand(
    Guid UserId,
    Stream Content,
    string FileName,
    string ContentType,
    long ContentLength) : IRequest<UserProfileDto>;

public class InvalidAvatarImageException : Exception
{
    public InvalidAvatarImageException(string message) : base(message) { }
}

public class UploadMyAvatarCommandHandler : IRequestHandler<UploadMyAvatarCommand, UserProfileDto>
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp",
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly IUserProfileRepository _repository;
    private readonly IFileStorage _fileStorage;

    public UploadMyAvatarCommandHandler(IUserProfileRepository repository, IFileStorage fileStorage)
    {
        _repository = repository;
        _fileStorage = fileStorage;
    }

    public async Task<UserProfileDto> Handle(UploadMyAvatarCommand request, CancellationToken cancellationToken)
    {
        if (request.ContentLength <= 0 || request.ContentLength > MaxFileSizeBytes)
        {
            throw new InvalidAvatarImageException("A imagem deve ter até 5MB.");
        }

        if (!AllowedContentTypes.Contains(request.ContentType))
        {
            throw new InvalidAvatarImageException("Formato de imagem não suportado. Envie JPG, PNG ou WEBP.");
        }

        var profile = await _repository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new UserProfileNotFoundException();

        var stored = await _fileStorage.SaveAsync(request.Content, request.FileName, request.ContentType, cancellationToken);

        profile.SetAvatarUrl(stored.Url);
        _repository.Update(profile);
        await _repository.SaveChangesAsync(cancellationToken);

        return new UserProfileDto(profile.Id, profile.Email, profile.Name, profile.AvatarUrl, profile.PixKey);
    }
}
