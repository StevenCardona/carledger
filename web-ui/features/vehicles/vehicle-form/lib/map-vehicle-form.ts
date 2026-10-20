import type { IVehicleApiDetail } from "@/features/vehicles/shared/types/vehicle-detail";
import {
  emptyVehicleFormValues,
  type VehicleFormValues,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import type {
  ICreateVehicleBody,
  IUpdateVehicleBody,
} from "@/features/vehicles/vehicle-form/types/vehicle-write";

function optionalText(value: string): string | undefined {
  const trimmed = value.trim();
  return trimmed ? trimmed : undefined;
}

function optionalUuid(value: string): string | undefined {
  return optionalText(value);
}

function optionalNumber(value: string): number | undefined {
  const trimmed = value.trim();
  if (!trimmed) {
    return undefined;
  }
  return Number(trimmed);
}

export function toCreateVehicleBody(
  values: VehicleFormValues,
  displacementCc: number | null,
): ICreateVehicleBody {
  const purchasePriceAmount = optionalNumber(values.purchasePriceAmount);
  return {
    trimId: optionalUuid(values.trimId) ?? null,
    makeId: values.makeId,
    modelId: values.modelId,
    vehicleClassId: values.vehicleClassId,
    serviceTypeId: values.serviceTypeId,
    plate: values.plate.trim(),
    vin: optionalText(values.vin),
    engineNumber: optionalText(values.engineNumber),
    chassisNumber: optionalText(values.chassisNumber),
    modelYear: Number(values.modelYear),
    color: optionalText(values.color),
    displacementCc: displacementCc ?? undefined,
    fuelType: values.fuelType.trim(),
    capacity: optionalNumber(values.capacity),
    registrationCityId: optionalUuid(values.registrationCityId),
    registrationDate: optionalText(values.registrationDate),
    currentOdometer: Number(values.currentOdometer),
    purchaseDate: optionalText(values.purchaseDate),
    purchasePriceAmount,
    purchasePriceCurrency: purchasePriceAmount === undefined ? undefined : "COP",
    activity: {
      activityType: values.activityType,
      platformOrClient: optionalText(values.platformOrClient),
      startedOn: values.activityStartedOn,
    },
  };
}

export function toUpdateVehicleBody(
  values: VehicleFormValues,
  displacementCc: number | null,
): IUpdateVehicleBody {
  const created = toCreateVehicleBody(values, displacementCc);
  const { activity: _activity, ...body } = created;
  return body;
}

export function toFormValuesFromDetail(
  detail: IVehicleApiDetail,
): VehicleFormValues {
  const base = emptyVehicleFormValues();
  return {
    ...base,
    vehicleClassId: detail.vehicleClassId,
    serviceTypeId: detail.serviceTypeId,
    plate: detail.plate,
    makeId: detail.makeId ?? "",
    modelId: detail.modelId ?? "",
    trimId: detail.trimId ?? "",
    modelYear: String(detail.modelYear),
    fuelType: detail.fuelType ?? "",
    currentOdometer: String(detail.currentOdometer),
    activityType:
      (detail.currentActivity?.activityType as VehicleFormValues["activityType"]) ??
      "personal",
    platformOrClient: detail.currentActivity?.platformOrClient ?? "",
    activityStartedOn:
      detail.currentActivity?.startedOn?.slice(0, 10) ?? base.activityStartedOn,
    vin: detail.vin ?? "",
    engineNumber: detail.engineNumber ?? "",
    chassisNumber: detail.chassisNumber ?? "",
    color: detail.color ?? "",
    capacity:
      detail.capacity === null || detail.capacity === undefined
        ? ""
        : String(detail.capacity),
    registrationCityId: detail.registrationCityId ?? "",
    registrationDate: detail.registrationDate?.slice(0, 10) ?? "",
    purchaseDate: detail.purchaseDate?.slice(0, 10) ?? "",
    purchasePriceAmount:
      detail.purchasePriceAmount === null ||
      detail.purchasePriceAmount === undefined
        ? ""
        : String(detail.purchasePriceAmount),
  };
}

export function hasActivityChanged(
  values: VehicleFormValues,
  detail: IVehicleApiDetail,
): boolean {
  const current = detail.currentActivity;
  if (!current) {
    return true;
  }
  const platform = optionalText(values.platformOrClient) ?? null;
  return (
    current.activityType !== values.activityType ||
    (current.platformOrClient ?? null) !== platform ||
    current.startedOn.slice(0, 10) !== values.activityStartedOn
  );
}
