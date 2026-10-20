import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";

import { VehicleReports } from "@/features/vehicles/reports/vehicle-reports";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Reportes",
  description:
    "Reportes mensuales y anuales: utilidad, costo por km, consumo y desglose por categoría.",
};

function ReportsFallback(): JSX.Element {
  return (
    <div className="mx-auto w-full max-w-5xl space-y-6">
      <Skeleton className="h-10 w-48" />
      <Skeleton className="h-28 w-full rounded-2xl" />
      <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
        <Skeleton className="h-28 rounded-2xl" />
        <Skeleton className="h-28 rounded-2xl" />
        <Skeleton className="h-28 rounded-2xl" />
      </div>
      <Skeleton className="h-48 rounded-2xl" />
    </div>
  );
}

/**
 * Vehicle reports route. Feature owns layout and data wiring.
 */
export default function ReportsPage(): JSX.Element {
  return (
    <Suspense fallback={<ReportsFallback />}>
      <VehicleReports />
    </Suspense>
  );
}
