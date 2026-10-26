/** Provider from GET/POST /providers (B-03). */
export interface IProviderApiItem {
  id: string;
  type: string;
  name: string;
  cityId: string | null;
  status: string;
}

export type ProviderType =
  | "workshop"
  | "fuel_station"
  | "car_wash"
  | "tow"
  | "insurer"
  | "tramitador"
  | "parts_store"
  | "other";

export interface ICreateProviderBody {
  type: ProviderType | string;
  name: string;
  cityId?: string | null;
}
