export interface IVehicleActivityApiItem {
  id: string;
  vehicleId: string;
  activityType: string;
  platformOrClient: string | null;
  startedOn: string;
  endedOn: string | null;
}
