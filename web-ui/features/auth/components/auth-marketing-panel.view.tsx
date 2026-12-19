import type { JSX } from "react";
import {
  AlertTriangle,
  Car,
  TrendingUp,
  Users,
} from "lucide-react";

/**
 * Static left marketing panel for the auth split layout (login-web.png).
 * Centered on mobile; left-aligned on desktop.
 */
export function AuthMarketingPanelView(): JSX.Element {
  return (
    <aside className="relative flex h-full flex-col items-center justify-between overflow-hidden bg-[linear-gradient(160deg,#EEF2FF_0%,#E0E7FF_45%,#DBEAFE_100%)] px-6 py-8 text-center lg:items-start lg:px-10 lg:py-8 lg:text-left xl:px-12">
      <div className="pointer-events-none absolute -right-16 top-24 size-72 rounded-full bg-primary/10 blur-3xl" />
      <div className="pointer-events-none absolute -bottom-10 left-10 size-56 rounded-full bg-secondary/15 blur-3xl" />

      <div className="relative z-10 flex w-full max-w-lg flex-col items-center space-y-5 lg:items-start lg:space-y-6">
        <div className="flex items-center gap-3">
          <div className="flex size-10 items-center justify-center rounded-xl bg-primary text-primary-foreground shadow-sm lg:size-11">
            <Car className="size-5 lg:size-6" aria-hidden />
          </div>
          <div className="text-left">
            <p className="text-lg font-bold text-primary">CarLedger</p>
            <p className="text-sm text-muted-foreground">
              Tu vehículo, en buenas manos
            </p>
          </div>
        </div>

        <div className="flex w-full flex-col items-center space-y-3 lg:items-start lg:space-y-4">
          <span className="inline-flex items-center gap-2 rounded-full border border-border/70 bg-white/70 px-3 py-1 text-xs font-medium text-foreground shadow-sm backdrop-blur">
            <span className="size-2 rounded-full bg-success" />
            Finanzas automotrices en Colombia
          </span>
          <h1 className="max-w-md text-[28px] leading-9 font-bold text-foreground lg:text-[32px] lg:leading-10">
            Sabe cuánto te cuesta o te genera cada vehículo
          </h1>
          <p className="max-w-md text-sm leading-6 text-muted-foreground lg:text-base">
            Controla gastos de operación, mantenimiento, combustible e ingresos
            netos en COP. Todo el historial de cada carro en un solo lugar.
          </p>
        </div>

        <div className="grid w-full max-w-lg gap-3 sm:grid-cols-2">
          <div className="rounded-2xl border border-border/80 bg-white p-3 text-left shadow-sm lg:p-4">
            <p className="text-sm text-muted-foreground">Resultado del mes</p>
            <p className="mt-1 text-[24px] leading-8 font-bold text-foreground lg:text-[28px] lg:leading-9">
              $ 1.250.000
            </p>
            <p className="mt-2 inline-flex items-center gap-1 rounded-full bg-success/10 px-2 py-0.5 text-xs font-medium text-success">
              <TrendingUp className="size-3.5" aria-hidden />
              +18% margen
            </p>
          </div>
          <div className="rounded-2xl border border-border/80 bg-white p-3 text-left shadow-sm lg:p-4">
            <p className="text-sm text-muted-foreground">Gastos · Junio</p>
            <p className="mt-1 text-[24px] leading-8 font-bold text-foreground lg:text-[28px] lg:leading-9">
              $ 482.750
            </p>
            <div className="mt-3 flex h-7 items-end gap-1 lg:h-8">
              {[40, 65, 45, 80, 55, 70].map((height, index) => (
                <span
                  key={index}
                  className="w-full rounded-sm bg-primary/20"
                  style={{ height: `${height}%` }}
                />
              ))}
            </div>
          </div>
          <div className="rounded-2xl border border-border/80 bg-white p-3 text-left shadow-sm sm:col-span-2 lg:p-4">
            <div className="flex items-start justify-between gap-3">
              <div>
                <p className="font-semibold text-foreground">
                  Toyota Corolla 2.0
                </p>
                <p className="text-sm text-muted-foreground">Placa ABC-123</p>
              </div>
              <span className="inline-flex items-center gap-1 rounded-full bg-warning/15 px-2 py-1 text-xs font-medium text-warning">
                <AlertTriangle className="size-3.5" aria-hidden />
                SOAT vence en 32 días
              </span>
            </div>
          </div>
        </div>
      </div>

      <div className="relative z-10 mt-6 flex w-full max-w-lg items-center justify-center gap-3 text-sm text-muted-foreground lg:mt-4 lg:justify-start">
        <div className="flex -space-x-2">
          {["bg-primary", "bg-secondary", "bg-info"].map((color) => (
            <span
              key={color}
              className={`inline-flex size-8 items-center justify-center rounded-full border-2 border-white ${color} text-white`}
            >
              <Users className="size-3.5" aria-hidden />
            </span>
          ))}
        </div>
        <p className="text-left">
          Utilizado por más de 2.500 conductores y administradores de flota en
          Colombia.
        </p>
      </div>
    </aside>
  );
}
