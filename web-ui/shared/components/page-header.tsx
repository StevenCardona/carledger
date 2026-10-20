import type { JSX, ReactNode } from "react";

import { cn } from "@/lib/utils";

export interface IPageHeaderProps {
  title: string;
  description?: string;
  actions?: ReactNode;
  className?: string;
}

/**
 * Screen title row with optional description and action slot.
 */
export function PageHeader({
  title,
  description,
  actions,
  className,
}: IPageHeaderProps): JSX.Element {
  return (
    <div
      className={cn(
        "flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between",
        className,
      )}
    >
      <div className="min-w-0 space-y-1">
        <h1 className="text-[32px] leading-10 font-bold text-foreground">
          {title}
        </h1>
        {description ? (
          <p className="max-w-2xl text-base text-muted-foreground">
            {description}
          </p>
        ) : null}
      </div>
      {actions ? (
        <div className="flex shrink-0 flex-wrap items-center gap-2">{actions}</div>
      ) : null}
    </div>
  );
}
