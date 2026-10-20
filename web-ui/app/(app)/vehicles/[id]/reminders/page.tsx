import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";

import { VehicleReminders } from "@/features/vehicles/reminders/vehicle-reminders";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Recordatorios",
  description:
    "Vencimientos, recordatorios y costos recurrentes del vehículo.",
};

interface IVehicleRemindersPageProps {
  params: Promise<{ id: string }>;
}

function RemindersFallback(): JSX.Element {
  return (
    <div className="mx-auto w-full max-w-3xl space-y-6">
      <Skeleton className="h-5 w-40" />
      <Skeleton className="h-12 w-full rounded-xl" />
      <Skeleton className="h-48 rounded-2xl" />
      <Skeleton className="h-48 rounded-2xl" />
    </div>
  );
}

/**
 * Vehicle reminders route. Feature owns layout and data wiring.
 */
export default async function VehicleRemindersPage({
  params,
}: IVehicleRemindersPageProps): Promise<JSX.Element> {
  const { id } = await params;

  return (
    <Suspense fallback={<RemindersFallback />}>
      <VehicleReminders vehicleId={id} />
    </Suspense>
  );
}
