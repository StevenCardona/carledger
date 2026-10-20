export interface ICatalogMake {
  id: string;
  code: string;
  name: string;
}

export interface ICatalogModel {
  id: string;
  makeId: string;
  code: string;
  name: string;
}

export interface ICatalogTrim {
  id: string;
  modelId: string;
  code: string;
  name: string;
  productionStartYear: number | null;
  productionEndYear: number | null;
  engine: string | null;
  displacementCc: number | null;
  fuelType: string | null;
  transmission: string | null;
  officialConsumptionKmPerGallon: number | null;
}

export interface ICatalogVehicleClass {
  id: string;
  code: string;
  name: string;
  group: string;
}

export interface ICatalogServiceType {
  id: string;
  code: string;
  name: string;
}
