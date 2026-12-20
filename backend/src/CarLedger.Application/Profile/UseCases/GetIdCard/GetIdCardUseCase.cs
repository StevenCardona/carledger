using System.Text.Json;
using CarLedger.Application.Shared.Results;
using CarLedger.Database.Shared.Repositories;
using CarLedger.Models.Legal;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.Application.Profile.UseCases.GetIdCard;

/// <summary>
/// The user's current cédula (data) and the list of every confirmed one.
/// </summary>
public class GetIdCardUseCase(IReadOnlyRepository<Document> documents)
{
    public async Task<Result<IdCardHistoryOutput>> ExecuteAsync(Guid actorId, CancellationToken cancellationToken)
    {
        List<Document> confirmedDocuments = await documents.Query()
            .Where(document => document.OwnerType == DocumentOwnerType.User
                && document.OwnerId == actorId
                && document.Type == DocumentType.IdentityCard
                && document.ConfirmedAt != null)
            .OrderByDescending(document => document.UploadedAt)
            .ToListAsync(cancellationToken);

        List<IdCardVersionOutput> history = confirmedDocuments
            .Select(document => new IdCardVersionOutput(document.Id, document.UploadedAt, document.IsCurrent))
            .ToList();

        IdCardOutput? current = null;
        Document? currentDocument = confirmedDocuments.FirstOrDefault(document => document.IsCurrent);
        if (currentDocument is not null)
        {
            IdCardFields fields = JsonSerializer.Deserialize<IdCardFields>(currentDocument.ReadFieldsJson!)!;
            current = new IdCardOutput(
                currentDocument.Id,
                currentDocument.UploadedAt,
                fields.DocumentNumber,
                fields.LastNames,
                fields.FirstNames,
                fields.BirthDate);
        }

        IdCardHistoryOutput output = new(current, history);

        return Result<IdCardHistoryOutput>.Success(output);
    }
}
