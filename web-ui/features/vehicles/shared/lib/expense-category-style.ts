import type { LucideIcon } from "lucide-react";
import {
  Droplets,
  FileText,
  Landmark,
  Shield,
  Wallet,
  Wrench,
} from "lucide-react";

import type { FilterChipAccent } from "@/shared/components/filter-chips";
import type { StatusBadgeTone } from "@/shared/components/status-badge";

export type ExpenseCategoryKind =
  | "fuel"
  | "maintenance"
  | "taxes"
  | "insurance"
  | "other";

export interface IExpenseCategoryStyle {
  kind: ExpenseCategoryKind;
  icon: LucideIcon;
  iconAccent: FilterChipAccent;
  categoryTone: StatusBadgeTone;
}

/**
 * Stable icon + color mapping by expense category (design-system §6.6).
 */
export function resolveExpenseCategoryStyle(
  categoryCode: string,
  hasMaintenance = false,
): IExpenseCategoryStyle {
  const code = categoryCode.toLowerCase();

  if (code.includes("fuel") || code.includes("combustible")) {
    return {
      kind: "fuel",
      icon: Droplets,
      iconAccent: "warning",
      categoryTone: "info",
    };
  }

  if (
    hasMaintenance ||
    code.includes("maint") ||
    code.includes("taller") ||
    code.includes("service")
  ) {
    return {
      kind: "maintenance",
      icon: Wrench,
      iconAccent: "info",
      categoryTone: "warning",
    };
  }

  if (code.includes("tax") || code.includes("impuesto") || code.includes("tecno")) {
    return {
      kind: "taxes",
      icon: Landmark,
      iconAccent: "muted",
      categoryTone: "muted",
    };
  }

  if (
    code.includes("insur") ||
    code.includes("seguro") ||
    code.includes("soat")
  ) {
    return {
      kind: "insurance",
      icon: Shield,
      iconAccent: "primary",
      categoryTone: "info",
    };
  }

  if (code.includes("other") || code.includes("otro")) {
    return {
      kind: "other",
      icon: FileText,
      iconAccent: "muted",
      categoryTone: "muted",
    };
  }

  return {
    kind: "other",
    icon: Wallet,
    iconAccent: "muted",
    categoryTone: "muted",
  };
}
