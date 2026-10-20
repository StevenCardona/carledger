import { apiAgent } from "@/lib/api/api-agent";

/**
 * Soft-deletes an income owned by the authenticated user.
 */
export function deleteIncome(incomeId: string): Promise<void> {
  return apiAgent.delete<void>(`/api/v1/incomes/${incomeId}`);
}