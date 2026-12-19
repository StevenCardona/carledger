import { useMemo } from "react";

export interface IVehicleLabelSource {
  makeName?: string | null;
  modelName?: string | null;
  plate?: string | null;
  displayName?: string | null;
}

/**
 * Short Spanish label for capture dialogs (make/model, else plate, else fallback).
 */
export function useVehicleLabel(
  detail: IVehicleLabelSource | null | undefined,
  fallback = "el vehículo",
): string {
  return useMemo(() => {
    if (!detail) {
      return fallback;
    }
    const name = [detail.makeName, detail.modelName].filter(Boolean).join(" ");
    if (name) {
      return name;
    }
    if (detail.displayName?.trim()) {
      return detail.displayName.trim();
    }
    return detail.plate || fallback;
  }, [detail, fallback]);
}
