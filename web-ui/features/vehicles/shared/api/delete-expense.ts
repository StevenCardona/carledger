import { apiAgent } from "@/lib/api/api-agent";

/**
 * Soft-deletes an expense (and linked fuel log / maintenance when present).
 */
export function deleteExpense(expenseId: string): Promise<void> {
  return apiAgent.delete<void>(`/api/v1/expenses/${expenseId}`);
}
