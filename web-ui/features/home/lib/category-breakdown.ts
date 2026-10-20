import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import type { ExpenseCategoryKind } from "@/features/vehicles/shared/lib/expense-category-style";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type {
  ICategoryBarChartProps,
  ICategoryBarMonth,
  ICategoryBarSegment,
} from "@/shared/components/category-bar-chart";

const KIND_ORDER: readonly ExpenseCategoryKind[] = [
  "fuel",
  "maintenance",
  "taxes",
  "insurance",
  "other",
];

const KIND_COLOR: Record<ExpenseCategoryKind, string> = {
  fuel: "bg-warning",
  maintenance: "bg-info",
  taxes: "bg-muted-foreground/50",
  insurance: "bg-primary",
  other: "bg-muted-foreground/30",
};

const KIND_LABEL: Record<ExpenseCategoryKind, string> = {
  fuel: "Combustible",
  maintenance: "Mantenimiento",
  taxes: "Impuestos",
  insurance: "Seguros",
  other: "Otros",
};

export interface ICategoryShareRow {
  id: ExpenseCategoryKind;
  label: string;
  amount: number;
  percent: number;
  colorClass: string;
}

function kindForExpense(expense: IVehicleExpenseApiItem): ExpenseCategoryKind {
  return resolveExpenseCategoryStyle(
    expense.categoryCode,
    Boolean(expense.maintenance),
  ).kind;
}

function monthKey(isoDate: string): string {
  return isoDate.slice(0, 7);
}

function monthShortLabel(yearMonth: string): string {
  const [year, month] = yearMonth.split("-").map(Number);
  if (!year || !month) {
    return yearMonth;
  }
  const label = new Intl.DateTimeFormat("es-CO", {
    month: "short",
    timeZone: "UTC",
  }).format(new Date(Date.UTC(year, month - 1, 1)));
  return label.replace(".", "");
}

/**
 * Single-period category breakdown with stable design-system colors.
 */
export function buildCategoryBreakdown(
  expenses: readonly IVehicleExpenseApiItem[],
  periodLabel: string,
): Pick<ICategoryBarChartProps, "months" | "legend"> & {
  shares: readonly ICategoryShareRow[];
} {
  if (expenses.length === 0) {
    return { months: [], legend: [], shares: [] };
  }

  const totals = new Map<ExpenseCategoryKind, number>();
  for (const expense of expenses) {
    const kind = kindForExpense(expense);
    totals.set(kind, (totals.get(kind) ?? 0) + expense.amount);
  }

  const ordered = KIND_ORDER.filter((kind) => (totals.get(kind) ?? 0) > 0);
  const grandTotal = ordered.reduce(
    (sum, kind) => sum + (totals.get(kind) ?? 0),
    0,
  );

  const legend = ordered.map((kind) => ({
    id: kind,
    label: KIND_LABEL[kind],
    colorClass: KIND_COLOR[kind],
  }));

  const segments: ICategoryBarSegment[] = ordered.map((kind) => {
    const amount = totals.get(kind) ?? 0;
    return {
      id: kind,
      label: KIND_LABEL[kind],
      percent: grandTotal > 0 ? Math.round((amount / grandTotal) * 100) : 0,
      colorClass: KIND_COLOR[kind],
    };
  });

  const shares: ICategoryShareRow[] = ordered.map((kind) => {
    const amount = totals.get(kind) ?? 0;
    return {
      id: kind,
      label: KIND_LABEL[kind],
      amount,
      percent: grandTotal > 0 ? Math.round((amount / grandTotal) * 100) : 0,
      colorClass: KIND_COLOR[kind],
    };
  });

  const months: ICategoryBarMonth[] = [
    {
      id: "period",
      label: periodLabel,
      segments,
    },
  ];

  return { months, legend, shares };
}

/**
 * Year mode: one stacked bar per calendar month that has expenses.
 */
export function buildMonthlyCategoryBreakdown(
  expenses: readonly IVehicleExpenseApiItem[],
  year: number,
): Pick<ICategoryBarChartProps, "months" | "legend"> & {
  shares: readonly ICategoryShareRow[];
} {
  const { shares, legend } = buildCategoryBreakdown(expenses, String(year));
  if (expenses.length === 0) {
    return { months: [], legend: [], shares: [] };
  }

  const byMonth = new Map<string, IVehicleExpenseApiItem[]>();
  for (const expense of expenses) {
    const key = monthKey(expense.date);
    const list = byMonth.get(key) ?? [];
    list.push(expense);
    byMonth.set(key, list);
  }

  const months: ICategoryBarMonth[] = [];
  for (let month = 1; month <= 12; month += 1) {
    const key = `${year}-${String(month).padStart(2, "0")}`;
    const monthExpenses = byMonth.get(key) ?? [];
    if (monthExpenses.length === 0) {
      months.push({
        id: key,
        label: monthShortLabel(key),
        segments: [],
      });
      continue;
    }
    const { months: built } = buildCategoryBreakdown(
      monthExpenses,
      monthShortLabel(key),
    );
    months.push({
      id: key,
      label: monthShortLabel(key),
      segments: built[0]?.segments ?? [],
    });
  }

  return { months, legend, shares };
}
