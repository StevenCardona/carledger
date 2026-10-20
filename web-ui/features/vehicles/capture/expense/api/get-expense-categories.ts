import { apiAgent } from "@/lib/api/api-agent";
import type { IExpenseCategory } from "@/features/vehicles/capture/expense/types/expense-category";

/**
 * Lists expense categories from the catalog.
 */
export function getExpenseCategories(): Promise<IExpenseCategory[]> {
  return apiAgent.get<IExpenseCategory[]>("/api/v1/catalog/expense-categories");
}
