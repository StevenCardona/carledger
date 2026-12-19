namespace CarLedger.WebServices.Application.Reference.UseCases.CreateReferenceRule;

public sealed class CreateReferenceRuleOutput
{
    public required Guid Id { get; init; }

    public required string Type { get; init; }

    public required bool Approved { get; init; }
}
