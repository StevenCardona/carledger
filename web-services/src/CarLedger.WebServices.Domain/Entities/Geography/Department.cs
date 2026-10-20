namespace CarLedger.WebServices.Domain.Entities.Geography;

/// <summary>
/// Colombian department (subdivision) containing cities.
/// </summary>
public sealed class Department : AuditableEntity
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public ICollection<City> Cities { get; set; } = new List<City>();
}

