/** Fleet from GET/POST /fleets (B-02). */
export interface IFleetApiItem {
  id: string;
  name: string;
  vehicleIds: string[];
}

export interface ICreateFleetBody {
  name: string;
  vehicleIds?: string[];
}

export interface IUpdateFleetBody {
  name: string;
}

export interface ISetFleetVehiclesBody {
  vehicleIds: string[];
}
