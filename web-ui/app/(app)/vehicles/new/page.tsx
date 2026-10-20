import type { Metadata } from "next";
import type { JSX } from "react";

import { VehicleForm } from "@/features/vehicles/vehicle-form/vehicle-form";

export const instant = false;

export const metadata: Metadata = {
  title: "Agregar vehículo",
  description:
    "Registra un vehículo con catálogo, clasificación, actividad y datos legales.",
};

/**
 * Create-vehicle route: mounts the vehicle form wizard.
 */
export default function NewVehiclePage(): JSX.Element {
  return <VehicleForm mode="create" />;
}
