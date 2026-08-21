using FluentAssertions;
using Moq;
using TripService.Application.Commands;
using TripService.Application.Exceptions;
using TripService.Domain.Entities;
using TripService.Domain.Services;
using Xunit;

namespace TripService.UnitTests.Commands;

public class AcceptInvitationCommandHandlerTests
{
    private readonly Mock<IInvitationRepository> _invitationRepository = new();
    private readonly Mock<ITripRepository> _tripRepository = new();
    private readonly Mock<ITripParticipantRepository> _participantRepository = new();

    private AcceptInvitationCommandHandler CreateHandler() => new(
        _invitationRepository.Object, _tripRepository.Object, _participantRepository.Object);

    [Fact]
    public async Task Handle_ComTokenValidoEEmailCorreto_AdicionaParticipante()
    {
        var tripId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var trip = new Trip("Viagem", null, null, null, "BRL", Guid.NewGuid());
        var invitation = new Invitation(tripId, "convidado@example.com", "token-valido", TimeSpan.FromDays(7), Guid.NewGuid());

        _invitationRepository.Setup(r => r.GetByTokenAsync("token-valido", It.IsAny<CancellationToken>())).ReturnsAsync(invitation);
        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(trip);
        _participantRepository.Setup(r => r.GetAsync(trip.Id, userId, It.IsAny<CancellationToken>())).ReturnsAsync((TripParticipant?)null);
        _participantRepository.Setup(r => r.ListByTripAsync(trip.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TripParticipant> { new(trip.Id, userId, TripRole.Member) });

        var handler = CreateHandler();
        var result = await handler.Handle(
            new AcceptInvitationCommand(userId, "convidado@example.com", "token-valido"), CancellationToken.None);

        result.Participants.Should().ContainSingle(p => p.UserId == userId);
        invitation.Status.Should().Be(InvitationStatus.Accepted);
    }

    [Fact]
    public async Task Handle_ComEmailDiferenteDoConvite_LancaInvalidInvitationException()
    {
        var tripId = Guid.NewGuid();
        var invitation = new Invitation(tripId, "convidado@example.com", "token-valido", TimeSpan.FromDays(7), Guid.NewGuid());

        _invitationRepository.Setup(r => r.GetByTokenAsync("token-valido", It.IsAny<CancellationToken>())).ReturnsAsync(invitation);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidInvitationException>(() =>
            handler.Handle(new AcceptInvitationCommand(Guid.NewGuid(), "outro@example.com", "token-valido"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComConviteAbertoSemEmail_AdicionaParticipanteIndependenteDoEmail()
    {
        var tripId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var trip = new Trip("Viagem", null, null, null, "BRL", Guid.NewGuid());
        var invitation = new Invitation(tripId, null, "token-aberto", TimeSpan.FromDays(7), Guid.NewGuid());

        _invitationRepository.Setup(r => r.GetByTokenAsync("token-aberto", It.IsAny<CancellationToken>())).ReturnsAsync(invitation);
        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(trip);
        _participantRepository.Setup(r => r.GetAsync(trip.Id, userId, It.IsAny<CancellationToken>())).ReturnsAsync((TripParticipant?)null);
        _participantRepository.Setup(r => r.ListByTripAsync(trip.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TripParticipant> { new(trip.Id, userId, TripRole.Member) });

        var handler = CreateHandler();
        var result = await handler.Handle(
            new AcceptInvitationCommand(userId, "qualquer-usuario@example.com", "token-aberto"), CancellationToken.None);

        result.Participants.Should().ContainSingle(p => p.UserId == userId);
        invitation.Status.Should().Be(InvitationStatus.Accepted);
    }

    [Fact]
    public async Task Handle_ComTokenInexistente_LancaInvalidInvitationException()
    {
        _invitationRepository.Setup(r => r.GetByTokenAsync("invalido", It.IsAny<CancellationToken>())).ReturnsAsync((Invitation?)null);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidInvitationException>(() =>
            handler.Handle(new AcceptInvitationCommand(Guid.NewGuid(), "qualquer@example.com", "invalido"), CancellationToken.None));
    }
}
