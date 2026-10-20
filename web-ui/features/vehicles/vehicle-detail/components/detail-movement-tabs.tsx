"use client";

import type { JSX, ReactNode } from "react";
import { Banknote, Droplets, Paperclip, Pencil, Trash2 } from "lucide-react";

import { INCOME_PERIOD_OPTIONS } from "@/features/vehicles/capture/income/types/income-form-schema";
import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import type { VehicleDetailSectionId } from "@/features/vehicles/shared/types/vehicle-detail";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type { IVehicleFuelLogApiItem } from "@/features/vehicles/shared/types/vehicle-fuel-log";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import { TransactionRow } from "@/shared/components/transaction-row";
import { formatIsoDateEsCO } from "@/shared/lib/format-es-co";

export interface IDetailMovementTabsProps {
  activeSection: VehicleDetailSectionId;
  sectionLoading: boolean;
  tabExpenses: readonly IVehicleExpenseApiItem[];
  fuelLogs: readonly IVehicleFuelLogApiItem[];
  incomes: readonly IVehicleIncomeApiItem[];
  onPreviewAttachment: (attachmentId: string) => void;
  onEditExpense: (expense: IVehicleExpenseApiItem) => void;
  onDeleteExpense: (expenseId: string) => void;
  onDeleteFuel: (expenseId: string) => void;
  onEditIncome: (income: IVehicleIncomeApiItem) => void;
  onDeleteIncome: (incomeId: string) => void;
}

function SectionEmpty({
  title,
  description,
}: {
  title: string;
  description: string;
}): JSX.Element {
  return (
    <div className="rounded-2xl bg-surface-card px-6 py-12 text-center shadow-sm ring-1 ring-border/60">
      <p className="text-lg font-semibold text-foreground">{title}</p>
      <p className="mt-1 text-sm text-muted-foreground">{description}</p>
    </div>
  );
}

function RowActions({
  onEdit,
  onDelete,
}: {
  onEdit?: () => void;
  onDelete: () => void;
}): JSX.Element {
  return (
    <>
      {onEdit ? (
        <button
          type="button"
          className="inline-flex items-center gap-1 text-xs font-semibold text-primary hover:underline"
          onClick={onEdit}
        >
          <Pencil className="size-3" aria-hidden />
          Editar
        </button>
      ) : null}
      <button
        type="button"
        className="inline-flex items-center gap-1 text-xs font-semibold text-destructive hover:underline"
        onClick={onDelete}
      >
        <Trash2 className="size-3" aria-hidden />
        Eliminar
      </button>
    </>
  );
}

function AttachmentButton({
  onClick,
}: {
  onClick: () => void;
}): JSX.Element {
  return (
    <button
      type="button"
      className="inline-flex size-8 shrink-0 items-center justify-center rounded-lg border border-border bg-background text-primary shadow-sm transition-colors hover:bg-muted hover:text-primary focus-visible:outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
      aria-label="Ver foto"
      title="Ver foto"
      onClick={onClick}
    >
      <Paperclip className="size-4" aria-hidden />
    </button>
  );
}

function expenseSubtitle(expense: IVehicleExpenseApiItem): string {
  if (expense.maintenance) {
    const lineCount = expense.maintenance.items.length;
    const linesHint =
      lineCount > 0
        ? `${lineCount} ${lineCount === 1 ? "línea" : "líneas"}`
        : null;
    return [
      expense.maintenance.type,
      expense.maintenance.notes,
      linesHint,
      `${new Intl.NumberFormat("es-CO").format(expense.odometer)} km`,
    ]
      .filter(Boolean)
      .join(" · ");
  }

  return [
    expense.providerName,
    `${new Intl.NumberFormat("es-CO").format(expense.odometer)} km`,
  ]
    .filter(Boolean)
    .join(" · ");
}

/**
 * Expenses / fuel / incomes tab panels for the vehicle detail screen.
 */
export function DetailMovementTabs({
  activeSection,
  sectionLoading,
  tabExpenses,
  fuelLogs,
  incomes,
  onPreviewAttachment,
  onEditExpense,
  onDeleteExpense,
  onDeleteFuel,
  onEditIncome,
  onDeleteIncome,
}: IDetailMovementTabsProps): JSX.Element | null {
  if (sectionLoading) {
    return null;
  }

  if (activeSection === "expenses") {
    if (tabExpenses.length === 0) {
      return (
        <SectionEmpty
          title="Sin gastos"
          description="Aún no hay gastos registrados (el combustible tiene su propia pestaña)."
        />
      );
    }
    return (
      <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
        {tabExpenses.map((expense) => {
          const style = resolveExpenseCategoryStyle(
            expense.categoryCode,
            Boolean(expense.maintenance),
          );
          const titleAccessory: ReactNode = expense.attachmentId ? (
            <AttachmentButton
              onClick={() => onPreviewAttachment(expense.attachmentId!)}
            />
          ) : null;
          return (
            <TransactionRow
              key={expense.id}
              icon={style.icon}
              title={expense.description?.trim() || expense.categoryName}
              subtitle={expenseSubtitle(expense)}
              categoryLabel={expense.categoryName}
              categoryTone={style.categoryTone}
              iconAccent={style.iconAccent}
              amount={-Math.abs(expense.amount)}
              currency={expense.currency}
              dateLabel={formatIsoDateEsCO(expense.date)}
              titleAccessory={titleAccessory}
              actions={
                <RowActions
                  onEdit={() => onEditExpense(expense)}
                  onDelete={() => onDeleteExpense(expense.id)}
                />
              }
            />
          );
        })}
      </section>
    );
  }

  if (activeSection === "fuel") {
    if (fuelLogs.length === 0) {
      return (
        <SectionEmpty
          title="Sin tanqueos"
          description="Aún no hay registros de combustible para este vehículo."
        />
      );
    }
    return (
      <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
        {fuelLogs.map((log) => (
          <TransactionRow
            key={log.id}
            icon={Droplets}
            title={`${log.gallons.toLocaleString("es-CO", { maximumFractionDigits: 2 })} gal · ${log.fuelType}`}
            subtitle={[
              `${new Intl.NumberFormat("es-CO").format(log.odometer)} km`,
              log.isFullTank ? "Tanque lleno" : "Parcial",
              `$${new Intl.NumberFormat("es-CO").format(log.pricePerGallon)}/gal`,
            ].join(" · ")}
            categoryLabel="Combustible"
            categoryTone="info"
            iconAccent="warning"
            amount={-Math.abs(log.amount)}
            currency={log.currency}
            dateLabel={formatIsoDateEsCO(log.date)}
            actions={
              <RowActions onDelete={() => onDeleteFuel(log.expenseId)} />
            }
          />
        ))}
      </section>
    );
  }

  if (activeSection === "incomes") {
    if (incomes.length === 0) {
      return (
        <SectionEmpty
          title="Sin ingresos"
          description="Aún no hay ingresos registrados para este vehículo."
        />
      );
    }
    return (
      <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
        {incomes.map((income) => {
          const periodLabel =
            INCOME_PERIOD_OPTIONS.find(
              (option) => option.value === income.period,
            )?.label ?? income.period;
          return (
            <TransactionRow
              key={income.id}
              icon={Banknote}
              title={income.description?.trim() || "Ingreso"}
              subtitle={periodLabel}
              categoryLabel="Ingreso"
              categoryTone="success"
              iconAccent="success"
              amount={Math.abs(income.amount)}
              currency={income.currency}
              dateLabel={formatIsoDateEsCO(income.date)}
              actions={
                <RowActions
                  onEdit={() => onEditIncome(income)}
                  onDelete={() => onDeleteIncome(income.id)}
                />
              }
            />
          );
        })}
      </section>
    );
  }

  return null;
}
