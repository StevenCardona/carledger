import type { Metadata } from "next";
import type { JSX } from "react";
import Link from "next/link";

import { PageHeader } from "@/shared/components/page-header";
import { Button } from "@/shared/components/ui/button";
import { APP_ROUTES } from "@/shared/layout/navigation";

export const instant = false;

export const metadata: Metadata = {
  title: "Agregar vehículo",
  description: "Alta de vehículo. Formulario completo en un paso posterior.",
};

/**
 * Stub destination for the add-vehicle CTA until web-ui-05.
 */
export default function NewVehiclePage(): JSX.Element {
  return (
    <div className="mx-auto w-full max-w-3xl space-y-6">
      <PageHeader
        title="Agregar vehículo"
        description="El formulario de alta llega en el siguiente paso de la web."
        actions={
          <Button asChild variant="outline">
            <Link href={APP_ROUTES.vehicles}>Volver a la lista</Link>
          </Button>
        }
      />
    </div>
  );
}
