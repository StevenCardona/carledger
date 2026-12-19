import type { JSX, ReactNode } from "react";

import { Button } from "@/shared/components/ui/button";
import { cn } from "@/lib/utils";

export interface ISoftWarningProps {
  message: string;
  onSaveAnyway: () => void;
  saveLabel?: string;
  disabled?: boolean;
  className?: string;
  children?: ReactNode;
}

/**
 * Amber soft validation banner with "Guardar de todos modos" (UX-11).
 */
export function SoftWarning({
  message,
  onSaveAnyway,
  saveLabel = "Guardar de todos modos",
  disabled = false,
  className,
  children,
}: ISoftWarningProps): JSX.Element {
  return (
    <div
      role="status"
      className={cn(
        "rounded-xl border border-amber-300/80 bg-amber-50 px-3 py-3 text-sm text-amber-950",
        className,
      )}
    >
      <p>{message}</p>
      {children}
      <div className="mt-3">
        <Button
          type="button"
          variant="outline"
          size="sm"
          disabled={disabled}
          className="min-h-11 border-amber-400 bg-background text-amber-950 hover:bg-amber-100"
          onClick={onSaveAnyway}
        >
          {saveLabel}
        </Button>
      </div>
    </div>
  );
}
