"use client";

import type { JSX } from "react";

import { cn } from "@/lib/utils";

export interface IFilterChipOption {
  id: string;
  label: string;
  count?: number;
}

export interface IFilterChipsProps {
  options: readonly IFilterChipOption[];
  value: string;
  onChange: (id: string) => void;
  className?: string;
  ariaLabel?: string;
}

/**
 * Pill filter chips. Selected uses brand primary; others are outline.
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

        return (
          <button
            key={option.id}
            type="button"
            role="tab"
            aria-selected={selected}
            onClick={() => onChange(option.id)}
            className={cn(
              "rounded-full px-3.5 py-1.5 text-sm font-medium transition-colors",
              selected
                ? "bg-primary text-primary-foreground"
                : "border border-border bg-surface-card text-muted-foreground hover:bg-muted hover:text-foreground",
            )}
          >
            {option.label}
            {countSuffix}
          </button>
        );
      })}
    </div>
  );
}
