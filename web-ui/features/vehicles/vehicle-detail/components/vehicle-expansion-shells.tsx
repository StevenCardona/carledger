"use client";

import type { JSX } from "react";

interface IShellCardProps {
  title: string;
  description: string;
}

function ShellCard({ title, description }: IShellCardProps): JSX.Element {
  return (
    <section className="space-y-2 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <h2 className="text-base font-semibold">{title}</h2>
      <p className="text-sm text-muted-foreground">{description}</p>
    </section>
  );
}

/**
 * Thin Ficha shells for specs still waiting on published APIs (22–25).
 * Prefer empty states over invented data.
 */
export function VehicleExpansionShells(): JSX.Element {
  return (
    <div className="space-y-4">
      <ShellCard
        title="Plan de mantenimiento"
        description="No hay plan configurado. Mantén tus pendientes mientras llega el plan estructurado."
      />
      <ShellCard
        title="Salud del vehículo"
        description="Indicador de salud pendiente del API. Aquí verás el estado cuando esté disponible."
      />
      <ShellCard
        title="Importar histórico"
        description="La importación de gastos e ingresos históricos estará disponible en una próxima entrega."
      />
      <ShellCard
        title="Ficha para compradores"
        description="Sin ficha pública. Podrás generar un resumen para compradores cuando el contrato esté publicado."
      />
    </div>
  );
}
