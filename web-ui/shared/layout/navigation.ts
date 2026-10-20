import type { LucideIcon } from "lucide-react";
import { Car, Home } from "lucide-react";

/**
 * Canonical app route paths for web-ui.
 */
export const APP_ROUTES = {
  home: "/",
  vehicles: "/vehicles",
  vehicleNew: "/vehicles/new",
  onboarding: "/onboarding",
  signIn: "/sign-in",
  signUp: "/sign-up",
} as const;

/** Vehicle reminders screen path helper. */
export function vehicleRemindersHref(vehicleId: string): string {
  return `/vehicles/${vehicleId}/reminders`;
}

export type AppRoutePath = (typeof APP_ROUTES)[keyof typeof APP_ROUTES];

export interface INavItem {
  href: AppRoutePath;
  label: string;
  icon: LucideIcon;
  enabled: boolean;
}

/**
 * Primary sidebar navigation (MVP chrome).
 */
export const SIDEBAR_NAV_ITEMS: readonly INavItem[] = [
  {
    href: APP_ROUTES.home,
    label: "Inicio",
    icon: Home,
    enabled: true,
  },
  {
    href: APP_ROUTES.vehicles,
    label: "Mis vehículos",
    icon: Car,
    enabled: true,
  },
] as const;

/**
 * Mobile bottom bar items (profile slot is UserButton in the shell).
 */
export const MOBILE_NAV_ITEMS: readonly INavItem[] = [
  {
    href: APP_ROUTES.home,
    label: "Inicio",
    icon: Home,
    enabled: true,
  },
  {
    href: APP_ROUTES.vehicles,
    label: "Mis vehículos",
    icon: Car,
    enabled: true,
  },
] as const;
