import type { Metadata } from "next";
import type { JSX } from "react";

import { ExpenseForm } from "@/features/vehicles/expense-form/expense-form";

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
 * New expense route: mounts the quick expense form for a vehicle.
 */
export default async function NewExpensePage({
  params,
}: INewExpensePageProps): Promise<JSX.Element> {
  const { id } = await params;
  return <ExpenseForm vehicleId={id} />;
}
