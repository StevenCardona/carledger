namespace CarLedger.WebServices.Domain.Constants;

/// <summary>Permission actions for <c>IVehicleAccessService</c> (design B-01 matrix).</summary>
public static class VehicleAccessActions
{
    public const string View = "view";
    public const string RecordMovement = "record_movement";
    public const string EditOwnMovement = "edit_own_movement";
    public const string EditAnyMovement = "edit_any_movement";
    public const string ManagePending = "manage_pending";
    public const string EditAnyPending = "edit_any_pending";
    public const string EditVehicle = "edit_vehicle";
    public const string Invite = "invite";
    public const string RemoveVehicle = "remove_vehicle";
}
