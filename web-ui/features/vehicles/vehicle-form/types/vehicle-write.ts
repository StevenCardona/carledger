export interface ICreateVehicleActivityBody {
  activityType: string;
  platformOrClient?: string | null;
  startedOn: string;
}

export interface ICreateVehicleBody {
  trimId?: string | null;
  makeId?: string | null;
  modelId?: string | null;
  customMake?: string | null;
  customModel?: string | null;
  vehicleClassId: string;
  serviceTypeId: string;
  plate: string;
  vin?: string | null;
  engineNumber?: string | null;
  chassisNumber?: string | null;
  modelYear: number;
  color?: string | null;
  displacementCc?: number | null;
  fuelType: string;
  capacity?: number | null;
  registrationCityId?: string | null;
  registrationDate?: string | null;
  currentOdometer: number;
  purchaseDate?: string | null;
  purchasePriceAmount?: number | null;
  purchasePriceCurrency?: string | null;
  activity: ICreateVehicleActivityBody;
}

export interface IUpdateVehicleBody {
  trimId?: string | null;
  makeId?: string | null;
  modelId?: string | null;
  customMake?: string | null;
  customModel?: string | null;
  vehicleClassId: string;
  serviceTypeId: string;
  plate: string;
  vin?: string | null;
  engineNumber?: string | null;
  chassisNumber?: string | null;
  modelYear: number;
  color?: string | null;
  displacementCc?: number | null;
  fuelType: string;
  capacity?: number | null;
  registrationCityId?: string | null;
  registrationDate?: string | null;
  currentOdometer: number;
  purchaseDate?: string | null;
  purchasePriceAmount?: number | null;
  purchasePriceCurrency?: string | null;
}

export interface IChangeVehicleActivityBody {
  activityType: string;
  platformOrClient?: string | null;
  startedOn: string;
}

export interface IVehicleWriteResult {
  id: string;
  plate: string;
}
