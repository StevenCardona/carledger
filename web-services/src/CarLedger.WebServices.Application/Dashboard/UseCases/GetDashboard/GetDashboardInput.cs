namespace CarLedger.WebServices.Application.Dashboard.UseCases.GetDashboard;

public sealed class GetDashboardInput
{
    /// <summary>Set by the API from the JWT; not accepted from the client.</summary>
    public string ClerkUserId { get; set; } = string.Empty;

    /// <summary>Optional scope; null means all the user's vehicles.</summary>
    public Guid? VehicleId { get; set; }

    /// <summary><c>month</c> (default) or <c>year</c>.</summary>
    public string? Period { get; set; }

    /// <summary>Defaults to the current year (Colombia).</summary>
    public int? Year { get; set; }

    /// <summary>Required for <c>month</c>; defaults to the current month.</summary>
    public int? Month { get; set; }
}
