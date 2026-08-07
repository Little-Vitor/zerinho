using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record ListAttachmentsQuery(Guid RequestingUserId, string BearerToken, Guid ExpenseId) : IRequest<IReadOnlyList<AttachmentDto>>;

public class ListAttachmentsQueryHandler : IRequestHandler<ListAttachmentsQuery, IReadOnlyList<AttachmentDto>>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseAttachmentRepository _attachmentRepository;
    private readonly ITripValidationService _tripValidationService;

    public ListAttachmentsQueryHandler(
        IExpenseRepository expenseRepository,
        IExpenseAttachmentRepository attachmentRepository,
        ITripValidationService tripValidationService)
    {
        _expenseRepository = expenseRepository;
        _attachmentRepository = attachmentRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<IReadOnlyList<AttachmentDto>> Handle(ListAttachmentsQuery request, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(request.ExpenseId, cancellationToken)
            ?? throw new ExpenseNotFoundException();

        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            expense.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var attachments = await _attachmentRepository.ListByExpenseAsync(expense.Id, cancellationToken);
        return attachments.Select(a => new AttachmentDto(a.Id, a.FileUrl, a.FileName, a.ContentType, a.UploadedAt)).ToList();
    }
}
