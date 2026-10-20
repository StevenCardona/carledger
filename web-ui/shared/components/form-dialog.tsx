"use client";

import type { JSX, ReactNode } from "react";

import {
  Dialog,
  DialogContent,
} from "@/shared/components/ui/dialog";
import { cn } from "@/lib/utils";

export interface IFormDialogProps {
  open: boolean;
  onOpenChange: (open: boolean) => void;
  children: ReactNode;
  className?: string;
  showCloseButton?: boolean;
}

/**
 * Standard scrollable dialog shell for capture/edit forms.
 */
export function FormDialog({
  open,
  onOpenChange,
  children,
  className,
  showCloseButton = true,
}: IFormDialogProps): JSX.Element {
  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent
        showCloseButton={showCloseButton}
        className={cn(
          "max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg",
          className,
        )}
      >
        {children}
      </DialogContent>
    </Dialog>
  );
}
