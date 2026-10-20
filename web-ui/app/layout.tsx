import type { Metadata } from "next";
import type { JSX, ReactNode } from "react";
import { Inter } from "next/font/google";

import { AppProviders } from "@/lib/providers";

import "./globals.css";

const inter = Inter({
  subsets: ["latin"],
  variable: "--font-sans",
  display: "swap",
});

export const metadata: Metadata = {
  title: {
    default: "CarLedger",
    template: "%s · CarLedger",
  },
  description:
    "Controla gastos, mantenimiento, combustible e ingresos de tus vehículos en Colombia.",
  openGraph: {
    title: "CarLedger",
    description:
      "Tu vehículo, en buenas manos. Finanzas automotrices en Colombia.",
    locale: "es_CO",
    type: "website",
  },
};

interface IRootLayoutProps {
  children: ReactNode;
}

export default function RootLayout({
  children,
}: IRootLayoutProps): JSX.Element {
  return (
    <html lang="es" className={`${inter.variable} h-full antialiased`}>
      <body className="min-h-full font-sans">
        <AppProviders>{children}</AppProviders>
      </body>
    </html>
  );
}
