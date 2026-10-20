import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateExpenseBody,
  ICreateExpenseResult,
} from "@/features/vehicles/capture/expense/types/expense-write";

export type IUpdateExpenseBody = ICreateExpenseBody & {
  attachmentId?: string | null;
  providerName?: string | null;
  paymentMethod?: string | null;
};

/**
 * Updates an expense owned by the authenticated user.
 */
export function updateExpense(
  expenseId: string,
  body: IUpdateExpenseBody,
): Promise<ICreateExpenseResult> {
  return apiAgent.put<ICreateExpenseResult>(`/api/v1/expenses/${expenseId}`, body);
}
