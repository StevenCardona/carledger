import type { Metadata } from "next";
import type { JSX } from "react";

import { VehicleForm } from "@/features/vehicles/vehicle-form/vehicle-form";

export const instant = false;

export const metadata: Metadata = {
  title: "Editar vehículo",
  description: "Actualiza la ficha técnica y la actividad del vehículo.",
};

interface IEditVehiclePageProps {
  params: Promise<{ id: string }>;
}

/**
 * Edit-vehicle route: mounts the vehicle form wizard in edit mode.
 */
export default async function EditVehiclePage({
  params,
}: IEditVehiclePageProps): Promise<JSX.Element> {
  const { id } = await params;
  return <VehicleForm mode="edit" vehicleId={id} />;
}
