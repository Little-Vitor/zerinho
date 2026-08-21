using FluentAssertions;
using Moq;
using TripService.Application.Commands;
using TripService.Application.Exceptions;
using TripService.Application.Interfaces;
using TripService.Domain.Entities;
using TripService.Domain.Services;
using Xunit;

namespace TripService.UnitTests.Commands;

public class InviteParticipantCommandHandlerTests
{
    private readonly Mock<ITripRepository> _tripRepository = new();
    private readonly Mock<ITripParticipantRepository> _participantRepository = new();
    private readonly Mock<IInvitationRepository> _invitationRepository = new();
    private readonly Mock<INotificationRepository> _notificationRepository = new();
    private readonly Mock<IInvitationTokenGenerator> _tokenGenerator = new();
    private readonly Mock<IIntegrationEventPublisher> _eventPublisher = new();
    private readonly Mock<IUserLookupService> _userLookupService = new();

    private InviteParticipantCommandHandler CreateHandler() => new(
        _tripRepository.Object,
        _participantRepository.Object,
        _invitationRepository.Object,
        _notificationRepository.Object,
        _tokenGenerator.Object,
        _eventPublisher.Object,
        _userLookupService.Object);

    private static Trip AnyTrip(Guid createdBy) => new("Viagem", null, null, null, "BRL", createdBy);

    [Fact]
    public async Task Handle_SemEmail_CriaConviteAbertoSemDispararEmailOuNotificacao()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, adminId, TripRole.Admin));
        _tokenGenerator.Setup(t => t.Generate()).Returns("token-aberto");

        var handler = CreateHandler();
        var result = await handler.Handle(
            new InviteParticipantCommand(adminId, "admin@example.com", "bearer-token", tripId, null), CancellationToken.None);

        result.Email.Should().BeNull();
        result.Token.Should().Be("token-aberto");

        _userLookupService.Verify(s => s.FindUserIdByEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _eventPublisher.Verify(p => p.PublishParticipantInvitedAsync(It.IsAny<ParticipantInvitedEvent>(), It.IsAny<CancellationToken>()), Times.Never);
        _notificationRepository.Verify(n => n.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Never);
        _invitationRepository.Verify(r => r.AddAsync(It.IsAny<Invitation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComEmailProprio_LancaSelfInvitationException()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, adminId, TripRole.Admin));

        var handler = CreateHandler();

        await Assert.ThrowsAsync<SelfInvitationException>(() =>
            handler.Handle(new InviteParticipantCommand(adminId, "admin@example.com", "bearer-token", tripId, "admin@example.com"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComEmailDeParticipanteExistente_LancaAlreadyParticipantException()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var existingUserId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, adminId, TripRole.Admin));
        _participantRepository.Setup(r => r.ListByTripAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TripParticipant> { new(tripId, existingUserId, TripRole.Member) });
        _userLookupService.Setup(s => s.FindUserIdByEmailAsync("convidado@example.com", "bearer-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUserId);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<AlreadyParticipantException>(() =>
            handler.Handle(new InviteParticipantCommand(adminId, "admin@example.com", "bearer-token", tripId, "convidado@example.com"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComEmailValido_PublicaEventoDeConviteEEnviaNotificacaoSeUsuarioExistir()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var invitedUserId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, adminId, TripRole.Admin));
        _participantRepository.Setup(r => r.ListByTripAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<TripParticipant>());
        _userLookupService.Setup(s => s.FindUserIdByEmailAsync("convidado@example.com", "bearer-token", It.IsAny<CancellationToken>()))
            .ReturnsAsync(invitedUserId);
        _tokenGenerator.Setup(t => t.Generate()).Returns("token-email");

        var handler = CreateHandler();
        var result = await handler.Handle(
            new InviteParticipantCommand(adminId, "admin@example.com", "bearer-token", tripId, "convidado@example.com"), CancellationToken.None);

        result.Email.Should().Be("convidado@example.com");
        _eventPublisher.Verify(p => p.PublishParticipantInvitedAsync(
            It.Is<ParticipantInvitedEvent>(e => e.Email == "convidado@example.com" && e.InvitationToken == "token-email"),
            It.IsAny<CancellationToken>()), Times.Once);
        _notificationRepository.Verify(n => n.AddAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
