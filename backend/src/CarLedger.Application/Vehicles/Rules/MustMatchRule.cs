namespace CarLedger.Application.Vehicles.Rules;

/// <summary>
/// Which card fields the form must equal (KB §5.2). <see cref="MustBeRead"/> must also be read by the AI;
/// <see cref="WhenRead"/> only has to match when the card shows them.
/// </summary>
public class MustMatchRule
{
    public List<string> MustBeRead { get; set; } = [];

    public List<string> WhenRead { get; set; } = [];
}
