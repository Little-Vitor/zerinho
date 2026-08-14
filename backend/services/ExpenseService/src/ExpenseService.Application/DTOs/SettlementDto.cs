namespace ExpenseService.Application.DTOs;

public record SettlementDto(Guid FromUserId, Guid ToUserId, decimal Amount, bool Paid);

public record PendingConfirmationDto(Guid Id, Guid FromUserId, Guid ToUserId, decimal Amount, DateTime PaidAt);

public record SettlementsResultDto(
    IReadOnlyList<SettlementDto> Transfers,
    IReadOnlyList<PendingConfirmationDto> PendingConfirmations);

public record ParticipantBalanceDto(Guid UserId, decimal TotalPaid, decimal TotalOwed, decimal Balance);
