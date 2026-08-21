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

        // Além do Id, verifica também por e-mail: se algum perfil com este e-mail já existir
        // (nunca deve haver dois), é órfão de uma conta excluída direto em auth.users sem
        // limpeza cross-service — o AuthService só permitiu este novo cadastro porque aquele
        // e-mail já não pertence a nenhuma conta ativa, então o perfil antigo é substituído.
        var existingByEmail = await _repository.GetByEmailAsync(request.Email, cancellationToken);
        if (existingByEmail is not null)
        {
            _repository.Remove(existingByEmail);
            // Salva a remoção antes de inserir o novo perfil — evita depender da ordem de
            // execução do EF Core dentro de um único SaveChanges quando há um índice único
            // de e-mail no banco (delete e insert precisam ficar em transações separadas).
            await _repository.SaveChangesAsync(cancellationToken);
        }

        var profile = new UserProfile(request.UserId, request.Email, request.Name);
        await _repository.AddAsync(profile, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }
}
