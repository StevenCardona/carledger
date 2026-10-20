import type { ComponentPropsWithoutRef, JSX, ReactNode } from "react";

import { cn } from "@/lib/utils";

/**
 * Red asterisk for required form fields (visual only; hide from AT).
 */
export function RequiredMark(): JSX.Element {
  return (
    <span className="text-destructive" aria-hidden="true">
      {" "}
      *
    </span>
  );
}

export interface IFieldLabelProps extends ComponentPropsWithoutRef<"label"> {
  children: ReactNode;
  /** When true, appends a red asterisk after the label text. */
  required?: boolean;
}

/**
 * Form field label with optional required asterisk.
 */
export function FieldLabel({
  children,
  required = false,
  className,
  ...props
}: IFieldLabelProps): JSX.Element {
  return (
    <label
      className={cn("text-sm font-medium text-foreground", className)}
      {...props}
    >
      {children}
      {required ? <RequiredMark /> : null}
    </label>
  );
}
