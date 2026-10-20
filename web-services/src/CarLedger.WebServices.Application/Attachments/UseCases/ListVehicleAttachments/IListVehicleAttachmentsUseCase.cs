using CarLedger.WebServices.Common.Results;

namespace CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;

public interface IListVehicleAttachmentsUseCase
{
    Task<Result<ListVehicleAttachmentsOutput>> ExecuteAsync(
        ListVehicleAttachmentsInput input,
        CancellationToken cancellationToken);
}
