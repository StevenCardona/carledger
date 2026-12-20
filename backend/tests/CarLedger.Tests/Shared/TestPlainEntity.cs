using CarLedger.Models.Shared;

namespace CarLedger.Tests.Shared;

/// <summary>
/// Non-auditable entity that exists only to test hard deletes.
/// </summary>
public class TestPlainEntity : Entity
{
    public string Name { get; set; } = string.Empty;
}
