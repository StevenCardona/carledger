"use client";

import type { JSX } from "react";
import { AlertTriangle, RefreshCw, WifiOff } from "lucide-react";

import { cn } from "@/lib/utils";
import { Button } from "@/shared/components/ui/button";

export interface IQueryErrorStateProps {
  title: string;
  message: string;
  onRetry: () => void;
  retryLabel?: string;
  /** Soft retry state (auto-retry in progress). */
  isRetrying?: boolean;
  /** `card` for inline panels; `page` for full-viewport gates. */
  variant?: "card" | "page";
}

/**
 * Shared error / retry UI for list, detail, dashboard, and session gates.
 */
export function QueryErrorState({
  title,
  message,
  onRetry,
  retryLabel = "Recargar",
  isRetrying = false,
  variant = "card",
}: IQueryErrorStateProps): JSX.Element {
  const isPage = variant === "page";
  const Icon = isPage ? (isRetrying ? RefreshCw : WifiOff) : AlertTriangle;

  return (
    <div
      className={cn(
        isPage
          ? "flex min-h-screen flex-col items-center justify-center bg-surface-page px-6 py-12"
          : undefined,
      )}
    >
      <div
        className={cn(
          "flex w-full flex-col items-center text-center",
          isPage
            ? "max-w-md rounded-2xl bg-surface-card px-8 py-12 shadow-sm ring-1 ring-border/60"
            : "min-h-[12rem] rounded-2xl bg-surface-card px-6 py-12 shadow-sm ring-1 ring-border/60",
        )}
      >
        <div
          className={cn(
            "flex items-center justify-center rounded-full",
            isPage ? "size-14" : "size-12",
            isRetrying ? "bg-warning/10" : "bg-destructive/10",
          )}
        >
          <Icon
            className={cn(
              isPage ? "size-7" : "size-6",
              isRetrying ? "text-warning" : "text-destructive",
              isRetrying && isPage && "animate-spin",
            )}
            aria-hidden
          />
        </div>
        <h2
          className={cn(
            "mt-4 font-semibold text-foreground",
            isPage ? "text-xl tracking-tight" : "text-lg",
          )}
        >
          {title}
        </h2>
        <p
          className="mt-2 max-w-md text-sm leading-relaxed text-muted-foreground"
          role="alert"
        >
          {message}
        </p>
        {isRetrying ? (
          <Button className="mt-6" type="button" onClick={onRetry}>
            <RefreshCw className="size-4" aria-hidden />
            Reintentar ahora
          </Button>
        ) : (
          <Button
            className="mt-6"
            type="button"
            variant={isPage ? "default" : "outline"}
            onClick={onRetry}
          >
            <RefreshCw className="size-4" aria-hidden />
            {retryLabel}
          </Button>
        )}
      </div>
      {isPage ? (
        <p className="mt-6 text-xs font-medium tracking-wide text-muted-foreground">
          CarLedger
        </p>
      ) : null}
    </div>
  );
}
