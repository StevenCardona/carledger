using CarLedger.Models.Shared;

namespace CarLedger.Models.Vehicles;

/// <summary>
/// A kilometre reading. Only added, never edited: a reading lower than the last one is rejected unless it is an
/// explicit correction (dashboard change), which is another row (KB §4.5).
/// </summary>
public class OdometerReading : AppendOnlyEntity
{
    public Guid VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public int Km { get; set; }

    public DateOnly ReadingDate { get; set; }

    public OdometerSource Source { get; set; }

    public bool IsCorrection { get; set; }

    /// <summary>
    /// Why a correction was made (for example "cambié el tablero"); required when <see cref="IsCorrection"/> is true.
    /// </summary>
    public string? Reason { get; set; }
}
