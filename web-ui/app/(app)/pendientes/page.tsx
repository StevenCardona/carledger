import type { Metadata } from "next";

import { PendientesScreen } from "@/features/pendientes/pendientes-screen";

export const metadata: Metadata = {
  title: "Pendientes · CarLedger",
};

/**
 * Global pendientes route (NAV-01).
 */
export default function PendientesPage() {
  return <PendientesScreen />;
}
