using FluentAssertions;
using Moq;
using TripService.Application.Commands;
using TripService.Application.Exceptions;
using TripService.Domain.Entities;
using TripService.Domain.Services;
using Xunit;

namespace TripService.UnitTests.Commands;

public class RemoveParticipantCommandHandlerTests
{
    private readonly Mock<ITripRepository> _tripRepository = new();
    private readonly Mock<ITripParticipantRepository> _participantRepository = new();

    private RemoveParticipantCommandHandler CreateHandler() => new(_tripRepository.Object, _participantRepository.Object);

    private static Trip AnyTrip(Guid createdBy) => new("Viagem", null, null, null, "BRL", createdBy);

    [Fact]
    public async Task Handle_QuandoRequisitanteNaoEAdmin_LancaNotTripAdminException()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var requesterId = Guid.NewGuid();
        var targetId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, requesterId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, requesterId, TripRole.Member));

        var handler = CreateHandler();

        await Assert.ThrowsAsync<NotTripAdminException>(() =>
            handler.Handle(new RemoveParticipantCommand(requesterId, tripId, targetId), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_QuandoAlvoEUnicoAdmin_LancaCannotRemoveLastAdminException()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, adminId, TripRole.Admin));
        _participantRepository.Setup(r => r.CountAdminsAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<CannotRemoveLastAdminException>(() =>
            handler.Handle(new RemoveParticipantCommand(adminId, tripId, adminId), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_QuandoAdminRemoveMembro_RemoveComSucesso()
    {
        var tripId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var memberId = Guid.NewGuid();

        _tripRepository.Setup(r => r.GetByIdAsync(tripId, It.IsAny<CancellationToken>())).ReturnsAsync(AnyTrip(adminId));
        _participantRepository.Setup(r => r.GetAsync(tripId, adminId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, adminId, TripRole.Admin));
        _participantRepository.Setup(r => r.GetAsync(tripId, memberId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TripParticipant(tripId, memberId, TripRole.Member));

        var handler = CreateHandler();
        await handler.Handle(new RemoveParticipantCommand(adminId, tripId, memberId), CancellationToken.None);

        _participantRepository.Verify(r => r.Remove(It.IsAny<TripParticipant>()), Times.Once);
    }
}
