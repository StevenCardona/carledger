"use client";

import { useEffect, useState, type JSX } from "react";

import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import { FieldLabel } from "@/shared/components/field-label";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";

export interface ICompletePendingDialogProps {
  open: boolean;
  title: string;
  estimatedAmount: number | null;
  currentOdometer: number;
  isSubmitting: boolean;
  onOpenChange: (open: boolean) => void;
  onSave: (values: {
    amount: number | null;
    date: string;
    odometerKm: number | null;
  }) => void;
  onSkipAmount: (values: {
    date: string;
    odometerKm: number | null;
  }) => void;
}

/**
 * "¿Cuánto pagaste?" dialog for completing a pending item (UX-06).
 */
export function CompletePendingDialog({
  open,
  title,
  estimatedAmount,
  currentOdometer,
  isSubmitting,
  onOpenChange,
  onSave,
  onSkipAmount,
}: ICompletePendingDialogProps): JSX.Element {
  const [amount, setAmount] = useState("");
  const [date, setDate] = useState(todayColombiaIsoDate());
  const [odometer, setOdometer] = useState(String(currentOdometer));

  useEffect(() => {
    if (!open) {
      return;
    }
    setAmount(
      estimatedAmount != null && estimatedAmount > 0
        ? String(Math.round(estimatedAmount))
        : "",
    );
    setDate(todayColombiaIsoDate());
    setOdometer(String(currentOdometer));
  }, [open, estimatedAmount, currentOdometer]);

  function parseOdometer(): number | null {
    const trimmed = odometer.trim();
    if (!trimmed) {
      return null;
    }
    const value = Number(trimmed);
    return Number.isInteger(value) ? value : null;
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>¿Cuánto pagaste?</DialogTitle>
          <DialogDescription>{title}</DialogDescription>
        </DialogHeader>
        <div className="space-y-3 py-2">
          <div className="space-y-1.5">
            <FieldLabel htmlFor="complete-amount">Valor</FieldLabel>
            <input
              id="complete-amount"
              type="number"
              inputMode="decimal"
              min={0}
              className={formFieldClassName}
              disabled={isSubmitting}
              value={amount}
              onChange={(event) => setAmount(event.target.value)}
            />
          </div>
          <div className="space-y-1.5">
            <FieldLabel htmlFor="complete-date">Fecha</FieldLabel>
            <input
              id="complete-date"
              type="date"
              className={formFieldClassName}
              disabled={isSubmitting}
              value={date}
              onChange={(event) => setDate(event.target.value)}
            />
          </div>
          <div className="space-y-1.5">
            <FieldLabel htmlFor="complete-odometer">Kilometraje</FieldLabel>
            <input
              id="complete-odometer"
              type="number"
              inputMode="numeric"
              min={0}
              className={formFieldClassName}
              disabled={isSubmitting}
              value={odometer}
              onChange={(event) => setOdometer(event.target.value)}
            />
          </div>
        </div>
        <DialogFooter className="gap-2 sm:gap-0">
          <Button
            type="button"
            variant="outline"
            disabled={isSubmitting}
            onClick={() => {
              onSkipAmount({ date, odometerKm: parseOdometer() });
            }}
          >
            Omitir valor
          </Button>
          <Button
            type="button"
            disabled={isSubmitting}
            onClick={() => {
              const parsed = amount.trim()
                ? Number(amount.replace(",", "."))
                : null;
              onSave({
                amount:
                  parsed != null && Number.isFinite(parsed) ? parsed : null,
                date,
                odometerKm: parseOdometer(),
              });
            }}
          >
            {isSubmitting ? "Guardando…" : "Guardar"}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
