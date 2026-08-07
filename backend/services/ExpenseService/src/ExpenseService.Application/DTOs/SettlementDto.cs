namespace ExpenseService.Application.DTOs;

public record SettlementDto(Guid FromUserId, Guid ToUserId, decimal Amount, bool Paid);

public record ParticipantBalanceDto(Guid UserId, decimal TotalPaid, decimal TotalOwed, decimal Balance);
