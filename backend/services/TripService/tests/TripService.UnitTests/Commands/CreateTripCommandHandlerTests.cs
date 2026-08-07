using FluentAssertions;
using Moq;
using TripService.Application.Commands;
using TripService.Domain.Entities;
using TripService.Domain.Services;
using Xunit;

namespace TripService.UnitTests.Commands;

public class CreateTripCommandHandlerTests
{
    private readonly Mock<ITripRepository> _tripRepository = new();
    private readonly Mock<ITripParticipantRepository> _participantRepository = new();

    private CreateTripCommandHandler CreateHandler() => new(_tripRepository.Object, _participantRepository.Object);

    [Fact]
    public async Task Handle_CriaViagemEAdicionaCriadorComoAdmin()
    {
        var userId = Guid.NewGuid();
        var handler = CreateHandler();

        var result = await handler.Handle(
            new CreateTripCommand(userId, "Viagem Teste", "desc", null, null, "BRL"),
            CancellationToken.None);

        result.Name.Should().Be("Viagem Teste");
        result.Participants.Should().ContainSingle(p => p.UserId == userId && p.Role == "Admin");
        _tripRepository.Verify(r => r.AddAsync(It.IsAny<Trip>(), It.IsAny<CancellationToken>()), Times.Once);
        _participantRepository.Verify(r => r.AddAsync(It.IsAny<TripParticipant>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
