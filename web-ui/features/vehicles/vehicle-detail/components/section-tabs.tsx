"use client";

import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";

import { cn } from "@/lib/utils";

export interface ISectionTabOption {
  id: string;
  label: string;
  icon?: LucideIcon;
  count?: number;
}

export interface ISectionTabsProps {
  options: readonly ISectionTabOption[];
  value: string;
  onChange: (id: string) => void;
  className?: string;
  ariaLabel?: string;
}

/**
 * Underline section tabs with optional counts (vehicle detail chrome).
 */
export function SectionTabs({
  options,
  value,
  onChange,
  className,
  ariaLabel = "Secciones del vehículo",
}: ISectionTabsProps): JSX.Element {
  return (
    <div
      role="tablist"
      aria-label={ariaLabel}
      className={cn(
        "flex gap-1 overflow-x-auto border-b border-border pb-px",
        className,
      )}
    >
      {options.map((option) => {
        const selected = option.id === value;
        const Icon = option.icon;
        const countSuffix =
          typeof option.count === "number" && option.count > 0
            ? ` (${option.count})`
            : "";

        return (
          <button
            key={option.id}
            type="button"
            role="tab"
            aria-selected={selected}
            onClick={() => onChange(option.id)}
            className={cn(
              "inline-flex shrink-0 items-center gap-1.5 border-b-2 px-3 py-2.5 text-sm font-medium transition-colors",
              selected
                ? "border-primary text-primary"
                : "border-transparent text-muted-foreground hover:text-foreground",
            )}
          >
            {Icon ? <Icon className="size-4" aria-hidden /> : null}
            {option.label}
            {countSuffix}
          </button>
        );
      })}
    </div>
  );
}
