import { apiAgent } from "@/lib/api/api-agent";
import type { IExpenseConcept } from "@/features/vehicles/shared/types/expense-concept";

/**
 * Lists expense concepts from GET /catalog/expense-concepts.
 */
export function getExpenseConcepts(): Promise<IExpenseConcept[]> {
  return apiAgent.get<IExpenseConcept[]>("/api/v1/catalog/expense-concepts");
}
