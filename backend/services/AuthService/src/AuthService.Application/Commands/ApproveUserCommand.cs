using AuthService.Application.Interfaces;
using AuthService.Domain.Services;
using MediatR;

namespace AuthService.Application.Commands;

public record ApproveUserCommand(string PlainToken) : IRequest<ApproveUserResult>;

public record ApproveUserResult(bool Found, bool AlreadyApproved, string? Name, string? Email);

public class ApproveUserCommandHandler : IRequestHandler<ApproveUserCommand, ApproveUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenGenerator _tokenGenerator;

    public ApproveUserCommandHandler(IUserRepository userRepository, ITokenGenerator tokenGenerator)
    {
        _userRepository = userRepository;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<ApproveUserResult> Handle(ApproveUserCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenGenerator.Hash(request.PlainToken);
        var user = await _userRepository.GetByApprovalTokenHashAsync(tokenHash, cancellationToken);

        if (user is null)
        {
            return new ApproveUserResult(Found: false, AlreadyApproved: false, Name: null, Email: null);
        }

        if (user.IsApproved)
        {
            return new ApproveUserResult(Found: true, AlreadyApproved: true, user.Name, user.Email);
        }

        user.Approve();
        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync(cancellationToken);

        return new ApproveUserResult(Found: true, AlreadyApproved: false, user.Name, user.Email);
    }
}
