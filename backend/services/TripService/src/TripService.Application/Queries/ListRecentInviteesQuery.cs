using MediatR;
using TripService.Domain.Services;

namespace TripService.Application.Queries;

public record RecentInviteeDto(string Email, DateTime InvitedAt);

public record ListRecentInviteesQuery(Guid RequestingUserId) : IRequest<IReadOnlyList<RecentInviteeDto>>;

public class ListRecentInviteesQueryHandler : IRequestHandler<ListRecentInviteesQuery, IReadOnlyList<RecentInviteeDto>>
{
    private const int RawFetchWindow = 50;
    private const int MaxResults = 8;

    private readonly IInvitationRepository _invitationRepository;

    public ListRecentInviteesQueryHandler(IInvitationRepository invitationRepository)
    {
        _invitationRepository = invitationRepository;
    }

    public async Task<IReadOnlyList<RecentInviteeDto>> Handle(ListRecentInviteesQuery request, CancellationToken cancellationToken)
    {
        var invitations = await _invitationRepository.ListRecentByInviterAsync(request.RequestingUserId, RawFetchWindow, cancellationToken);

        return invitations
            .Where(i => !string.IsNullOrWhiteSpace(i.Email))
            .GroupBy(i => i.Email)
            .Select(g => g.OrderByDescending(i => i.CreatedAt).First())
            .OrderByDescending(i => i.CreatedAt)
            .Take(MaxResults)
            .Select(i => new RecentInviteeDto(i.Email!, i.CreatedAt))
            .ToList();
    }
}
