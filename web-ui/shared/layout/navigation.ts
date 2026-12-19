import type { LucideIcon } from "lucide-react";
import { Car, ClipboardList, Home, Layers } from "lucide-react";

/**
 * Canonical app route paths for web-ui.
 */
export const APP_ROUTES = {
  home: "/",
  vehicles: "/vehicles",
  vehicleNew: "/vehicles/new",
  pendientes: "/pendientes",
  fleets: "/fleets",
  onboarding: "/onboarding",
  signIn: "/sign-in",
  signUp: "/sign-up",
} as const;

/** Vehicle pendientes tab path helper. */
export function vehiclePendientesHref(vehicleId: string): string {
  return `/vehicles/${vehicleId}?tab=pendientes`;
}

/** @deprecated Use vehiclePendientesHref */
export function vehicleRemindersHref(vehicleId: string): string {
  return vehiclePendientesHref(vehicleId);
}

export type AppRoutePath = (typeof APP_ROUTES)[keyof typeof APP_ROUTES];

export interface INavItem {
  href: AppRoutePath;
  label: string;
  icon: LucideIcon;
  enabled: boolean;
}

/**
 * Primary sidebar navigation (NAV-01).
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
  {
    href: APP_ROUTES.pendientes,
    label: "Pendientes",
    icon: ClipboardList,
    enabled: true,
  },
  {
    href: APP_ROUTES.fleets,
    label: "Flotas",
    icon: Layers,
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
  {
    href: APP_ROUTES.pendientes,
    label: "Pendientes",
    icon: ClipboardList,
    enabled: true,
  },
] as const;
