using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record UploadAttachmentCommand(
    Guid RequestingUserId,
    string BearerToken,
    Guid ExpenseId,
    Stream Content,
    string FileName,
    string ContentType,
    long ContentLength) : IRequest<AttachmentDto>;

public class InvalidAttachmentException : Exception
{
    public InvalidAttachmentException(string message) : base(message) { }
}

public class UploadAttachmentCommandHandler : IRequestHandler<UploadAttachmentCommand, AttachmentDto>
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp", "application/pdf",
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseAttachmentRepository _attachmentRepository;
    private readonly ITripValidationService _tripValidationService;
    private readonly IFileStorage _fileStorage;

    public UploadAttachmentCommandHandler(
        IExpenseRepository expenseRepository,
        IExpenseAttachmentRepository attachmentRepository,
        ITripValidationService tripValidationService,
        IFileStorage fileStorage)
    {
        _expenseRepository = expenseRepository;
        _attachmentRepository = attachmentRepository;
        _tripValidationService = tripValidationService;
        _fileStorage = fileStorage;
    }

    public async Task<AttachmentDto> Handle(UploadAttachmentCommand request, CancellationToken cancellationToken)
    {
        if (request.ContentLength <= 0 || request.ContentLength > MaxFileSizeBytes)
        {
            throw new InvalidAttachmentException("O arquivo deve ter até 5MB.");
        }

        if (!AllowedContentTypes.Contains(request.ContentType))
        {
            throw new InvalidAttachmentException("Formato de arquivo não suportado. Envie JPG, PNG, WEBP ou PDF.");
        }

        var expense = await _expenseRepository.GetByIdAsync(request.ExpenseId, cancellationToken)
            ?? throw new ExpenseNotFoundException();

        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            expense.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var stored = await _fileStorage.SaveAsync(request.Content, request.FileName, request.ContentType, cancellationToken);

        var attachment = new ExpenseAttachment(expense.Id, stored.Url, stored.FileName, stored.ContentType);
        await _attachmentRepository.AddAsync(attachment, cancellationToken);
        await _attachmentRepository.SaveChangesAsync(cancellationToken);

        return new AttachmentDto(attachment.Id, attachment.FileUrl, attachment.FileName, attachment.ContentType, attachment.UploadedAt);
    }
}
