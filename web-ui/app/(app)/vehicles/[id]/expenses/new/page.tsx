import type { Metadata } from "next";
import { redirect } from "next/navigation";

import {
  VEHICLE_ACTION_ADD_EXPENSE,
  vehicleDetailHref,
} from "@/features/vehicles/shared/constants/vehicle-actions";

export const instant = false;

export const metadata: Metadata = {
  title: "Registrar gasto",
  description:
    "Registra un gasto del vehículo: monto, categoría, odómetro y fecha.",
};

interface INewExpensePageProps {
  params: Promise<{ id: string }>;
}

/**
 * Legacy expense route: redirects to the detail dialog query action.
 */
export default async function NewExpensePage({
  params,
}: INewExpensePageProps): Promise<never> {
  const { id } = await params;
  redirect(vehicleDetailHref(id, VEHICLE_ACTION_ADD_EXPENSE));
}
