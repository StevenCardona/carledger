import type { Metadata } from "next";
import { redirect } from "next/navigation";

import {
  VEHICLE_ACTION_ADD_INCOME,
  vehicleDetailHref,
} from "@/features/vehicles/shared/constants/vehicle-actions";

export const instant = false;

export const metadata: Metadata = {
  title: "Registrar ingreso",
  description:
    "Registra un ingreso del vehículo: monto, fecha, periodo y actividad.",
};

interface INewIncomePageProps {
  params: Promise<{ id: string }>;
}

/**
 * Spec route: redirects to the detail dialog query action.
 */
export default async function NewIncomePage({
  params,
}: INewIncomePageProps): Promise<never> {
  const { id } = await params;
  redirect(vehicleDetailHref(id, VEHICLE_ACTION_ADD_INCOME));
}
