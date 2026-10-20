import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";

import { HomeDashboard } from "@/features/home/home-dashboard";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Inicio",
  description:
    "Resumen de control: gastos, ingresos, utilidad y vencimientos de tu flota.",
};

function HomeFallback(): JSX.Element {
  return (
    <div className="mx-auto w-full max-w-7xl space-y-6">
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
 * App home: fleet/vehicle control dashboard.
 */
export default function HomePage(): JSX.Element {
  return (
    <Suspense fallback={<HomeFallback />}>
      <HomeDashboard />
    </Suspense>
  );
}
