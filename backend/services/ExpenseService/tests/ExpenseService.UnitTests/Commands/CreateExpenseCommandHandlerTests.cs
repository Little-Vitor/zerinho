using ExpenseService.Application.Commands;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace ExpenseService.UnitTests.Commands;

public class CreateExpenseCommandHandlerTests
{
    private readonly Mock<IExpenseRepository> _expenseRepository = new();
    private readonly Mock<IExpenseParticipantRepository> _participantRepository = new();
    private readonly Mock<ICategoryRepository> _categoryRepository = new();
    private readonly Mock<ITripValidationService> _tripValidationService = new();
    private readonly Mock<IAuditLogRepository> _auditLogRepository = new();

    private CreateExpenseCommandHandler CreateHandler() => new(
        _expenseRepository.Object, _participantRepository.Object, _categoryRepository.Object,
        _tripValidationService.Object, _auditLogRepository.Object);

    private static Category AnyCategory(Guid? tripId = null) =>
        Category.CreateDefault(Guid.NewGuid(), "Alimentação", "restaurant", "#F2994A");

    [Fact]
    public async Task Handle_ComDadosValidos_CriaDespesaEDivideEntreParticipantes()
    {
        var tripId = Guid.NewGuid();
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var category = AnyCategory();

        _tripValidationService.Setup(t => t.GetTripParticipantsAsync(tripId, "token", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TripParticipantInfo(userA, true), new TripParticipantInfo(userB, false)]);
        _categoryRepository.Setup(c => c.GetByIdAsync(category.Id, It.IsAny<CancellationToken>())).ReturnsAsync(category);

        var handler = CreateHandler();
        var result = await handler.Handle(
            new CreateExpenseCommand(userA, "token", tripId, "Jantar", null, 100m, DateOnly.FromDateTime(DateTime.Today), null, category.Id, userA, [userA, userB], false),
            CancellationToken.None);

        result.Participants.Should().HaveCount(2);
        result.Participants.Sum(p => p.ShareAmount).Should().Be(100m);
        _expenseRepository.Verify(r => r.AddAsync(It.IsAny<Expense>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_QuandoRequisitanteNaoParticipaDaViagem_LancaNotTripParticipantException()
    {
        var tripId = Guid.NewGuid();
        var outsider = Guid.NewGuid();
        var participant = Guid.NewGuid();

        _tripValidationService.Setup(t => t.GetTripParticipantsAsync(tripId, "token", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TripParticipantInfo(participant, true)]);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<NotTripParticipantException>(() => handler.Handle(
            new CreateExpenseCommand(outsider, "token", tripId, "Jantar", null, 100m, DateOnly.FromDateTime(DateTime.Today), null, Guid.NewGuid(), participant, [participant], false),
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_QuandoParticipanteDaDespesaNaoPertenceAViagem_LancaInvalidExpenseParticipantsException()
    {
        var tripId = Guid.NewGuid();
        var tripMember = Guid.NewGuid();
        var outsider = Guid.NewGuid();
        var category = AnyCategory();

        _tripValidationService.Setup(t => t.GetTripParticipantsAsync(tripId, "token", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TripParticipantInfo(tripMember, true)]);
        _categoryRepository.Setup(c => c.GetByIdAsync(category.Id, It.IsAny<CancellationToken>())).ReturnsAsync(category);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidExpenseParticipantsException>(() => handler.Handle(
            new CreateExpenseCommand(tripMember, "token", tripId, "Jantar", null, 100m, DateOnly.FromDateTime(DateTime.Today), null, category.Id, tripMember, [tripMember, outsider], false),
            CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComCategoriaInexistente_LancaCategoryNotFoundException()
    {
        var tripId = Guid.NewGuid();
        var userA = Guid.NewGuid();

        _tripValidationService.Setup(t => t.GetTripParticipantsAsync(tripId, "token", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TripParticipantInfo(userA, true)]);
        _categoryRepository.Setup(c => c.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Category?)null);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<CategoryNotFoundException>(() => handler.Handle(
            new CreateExpenseCommand(userA, "token", tripId, "Jantar", null, 100m, DateOnly.FromDateTime(DateTime.Today), null, Guid.NewGuid(), userA, [userA], false),
            CancellationToken.None));
    }
}
