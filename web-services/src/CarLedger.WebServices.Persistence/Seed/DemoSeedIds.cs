namespace CarLedger.WebServices.Persistence.Seed;

/// <summary>
/// Fixed Guids and Clerk ids used by <see cref="DemoDataSeeder"/> for stable re-runs.
/// </summary>
public static class DemoSeedIds
{
    public static readonly Guid DepartmentCundinamarca = Guid.Parse("11111111-1111-1111-1111-111111111001");
    public static readonly Guid DepartmentBogotaDc = Guid.Parse("11111111-1111-1111-1111-111111111003");
    public static readonly Guid CityBogota = Guid.Parse("11111111-1111-1111-1111-111111111002");

    public static readonly Guid ClassAutomobile = Guid.Parse("22222222-2222-2222-2222-222222222001");
    public static readonly Guid ClassMotorcycle = Guid.Parse("22222222-2222-2222-2222-222222222002");
    public static readonly Guid ServiceParticular = Guid.Parse("22222222-2222-2222-2222-222222222011");
    public static readonly Guid ServicePublic = Guid.Parse("22222222-2222-2222-2222-222222222012");
    public static readonly Guid ServiceOfficial = Guid.Parse("22222222-2222-2222-2222-222222222013");
    public static readonly Guid ServiceDiplomatic = Guid.Parse("22222222-2222-2222-2222-222222222014");

    public static readonly Guid MakeSuzuki = Guid.Parse("33333333-3333-3333-3333-333333333001");
    public static readonly Guid MakeHonda = Guid.Parse("33333333-3333-3333-3333-333333333002");
    public static readonly Guid ModelSwift = Guid.Parse("33333333-3333-3333-3333-333333333011");
    public static readonly Guid ModelCb = Guid.Parse("33333333-3333-3333-3333-333333333012");
    public static readonly Guid TrimDzire2023 = Guid.Parse("33333333-3333-3333-3333-333333333021");
    public static readonly Guid TrimCb1602020 = Guid.Parse("33333333-3333-3333-3333-333333333022");

    public static readonly Guid CategoryMaintenance = Guid.Parse("44444444-4444-4444-4444-444444444001");
    public static readonly Guid CategoryFuel = Guid.Parse("44444444-4444-4444-4444-444444444002");
    public static readonly Guid CategoryAnnual = Guid.Parse("44444444-4444-4444-4444-444444444003");
    public static readonly Guid CategoryOwnership = Guid.Parse("44444444-4444-4444-4444-444444444004");
    public static readonly Guid CategoryOther = Guid.Parse("44444444-4444-4444-4444-444444444005");

    public static readonly Guid UserSteven = Guid.Parse("55555555-5555-5555-5555-555555555001");
    public static readonly Guid UserPrevSwift = Guid.Parse("55555555-5555-5555-5555-555555555002");
    public static readonly Guid UserPrevCb = Guid.Parse("55555555-5555-5555-5555-555555555003");

    public static readonly Guid VehicleSwift = Guid.Parse("66666666-6666-6666-6666-666666666001");
    public static readonly Guid VehicleCb = Guid.Parse("66666666-6666-6666-6666-666666666002");

    public const string ClerkUserSteven = "user_3Kn0y1h1c5abRPU0auq6xCKOYYW";
}
