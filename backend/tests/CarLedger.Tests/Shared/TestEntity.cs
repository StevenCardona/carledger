using CarLedger.Models.Shared;

namespace CarLedger.Tests.Shared;

/// <summary>
/// Auditable entity that exists only to test the repositories.
/// </summary>
public class TestEntity : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
}
