import type { IVehicleExpenseApiItem } from "@/features/vehicles/types/vehicle-expense";
import type {
  ICategoryBarChartProps,
  ICategoryBarMonth,
  ICategoryBarSegment,
} from "@/shared/components/category-bar-chart";

const CATEGORY_COLORS = [
  "bg-primary",
  "bg-warning",
  "bg-info",
  "bg-success",
  "bg-destructive/70",
  "bg-muted-foreground/40",
] as const;

function categoryColor(index: number): string {
  return CATEGORY_COLORS[index % CATEGORY_COLORS.length]!;
}

/**
 * Builds a single-period CategoryBarChart model from expenses.
 */
export function buildCategoryBreakdown(
  expenses: readonly IVehicleExpenseApiItem[],
  periodLabel: string,
): Pick<ICategoryBarChartProps, "months" | "legend"> {
  if (expenses.length === 0) {
    return { months: [], legend: [] };
  }

  const totals = new Map<string, { label: string; amount: number }>();
  for (const expense of expenses) {
    const key = expense.categoryCode || expense.categoryId;
    const existing = totals.get(key);
    if (existing) {
      existing.amount += expense.amount;
    } else {
      totals.set(key, {
        label: expense.categoryName || expense.categoryCode,
        amount: expense.amount,
      });
    }
  }

  const ordered = [...totals.entries()].sort(
    (a, b) => b[1].amount - a[1].amount,
  );
  const grandTotal = ordered.reduce((sum, [, item]) => sum + item.amount, 0);

  const legend = ordered.map(([id, item], index) => ({
    id,
    label: item.label,
    colorClass: categoryColor(index),
  }));

  const segments: ICategoryBarSegment[] = ordered.map(([id, item], index) => ({
    id,
    label: item.label,
    percent:
      grandTotal > 0 ? Math.round((item.amount / grandTotal) * 100) : 0,
    colorClass: categoryColor(index),
  }));

  const months: ICategoryBarMonth[] = [
    {
      id: "period",
      label: periodLabel,
      segments,
    },
  ];

  return { months, legend };
}
