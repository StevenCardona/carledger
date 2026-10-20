"use client";

import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";

import { cn } from "@/lib/utils";

export type FilterChipAccent =
  | "primary"
  | "warning"
  | "success"
  | "info"
  | "muted";

export interface IFilterChipOption {
  id: string;
  label: string;
  count?: number;
  icon?: LucideIcon;
  accent?: FilterChipAccent;
}

export interface IFilterChipsProps {
  options: readonly IFilterChipOption[];
  value: string;
  onChange: (id: string) => void;
  className?: string;
  ariaLabel?: string;
}

const accentSelected: Record<FilterChipAccent, string> = {
  primary: "bg-primary text-primary-foreground border-transparent",
  warning: "bg-warning text-white border-transparent",
  success: "bg-success text-white border-transparent",
  info: "bg-info text-white border-transparent",
  muted: "bg-muted-foreground/70 text-background border-transparent",
};

const accentIdle: Record<FilterChipAccent, string> = {
  primary:
    "border-primary/30 bg-primary/5 text-primary hover:bg-primary/10",
  warning:
    "border-warning/40 bg-warning/10 text-warning hover:bg-warning/15",
  success:
    "border-success/40 bg-success/10 text-success hover:bg-success/15",
  info: "border-info/40 bg-info/10 text-info hover:bg-info/15",
  muted:
    "border-border/80 bg-muted/60 text-muted-foreground hover:bg-muted hover:text-muted-foreground",
};

/**
 * Pill filter chips. Optional icon/accent; selected uses brand primary by default.
 */
export function FilterChips({
  options,
  value,
  onChange,
  className,
  ariaLabel = "Filtros",
}: IFilterChipsProps): JSX.Element {
  return (
    <div
      role="tablist"
      aria-label={ariaLabel}
      className={cn("flex flex-wrap gap-2", className)}
    >
      {options.map((option) => {
        const selected = option.id === value;
        const countSuffix =
          typeof option.count === "number" ? ` (${option.count})` : "";
        const accent = option.accent ?? "primary";
        const Icon = option.icon;

        return (
          <button
            key={option.id}
            type="button"
            role="tab"
            aria-selected={selected}
            onClick={() => onChange(option.id)}
            className={cn(
              "inline-flex items-center gap-1.5 rounded-full border px-4 py-2 text-sm font-medium transition-colors",
              selected
                ? option.accent
                  ? accentSelected[accent]
                  : "border-transparent bg-primary text-primary-foreground"
                : option.accent
                  ? accentIdle[accent]
                  : "border-border bg-surface-card text-muted-foreground hover:bg-muted hover:text-foreground",
            )}
          >
            {Icon ? <Icon className="size-3.5 shrink-0" aria-hidden /> : null}
            {option.label}
            {countSuffix}
          </button>
        );
      })}
    </div>
  );
}
