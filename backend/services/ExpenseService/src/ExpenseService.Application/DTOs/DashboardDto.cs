namespace ExpenseService.Application.DTOs;

public record ParticipantTotalDto(Guid UserId, decimal TotalPaid, decimal TotalOwed);

public record CategoryTotalDto(Guid CategoryId, string CategoryName, decimal Total);

public record DailyTotalDto(DateOnly Date, decimal Total);

public record DashboardDto(
    decimal TotalAmount,
    decimal AveragePerParticipant,
    IReadOnlyList<ParticipantTotalDto> TotalByParticipant,
    IReadOnlyList<ParticipantTotalDto> RankingByPaid,
    IReadOnlyList<CategoryTotalDto> TotalByCategory,
    IReadOnlyList<DailyTotalDto> DailyTotals);
