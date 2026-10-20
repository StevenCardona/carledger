import type { Metadata } from "next";
import { redirect } from "next/navigation";

import {
  VEHICLE_ACTION_ADD_FUEL,
  vehicleDetailHref,
} from "@/features/vehicles/shared/constants/vehicle-actions";

export const instant = false;

export const metadata: Metadata = {
  title: "Registrar tanqueo",
  description:
    "Registra un tanqueo del vehículo: galones, precio, odómetro y tanque lleno.",
};

interface INewFuelPageProps {
  params: Promise<{ id: string }>;
}

/**
 * Legacy fuel route: redirects to the detail dialog query action.
 */
export default async function NewFuelPage({
  params,
}: INewFuelPageProps): Promise<never> {
  const { id } = await params;
  redirect(vehicleDetailHref(id, VEHICLE_ACTION_ADD_FUEL));
}
