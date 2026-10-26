"use client";

import { useQuery } from "@tanstack/react-query";

import { getExpenseConcepts } from "@/features/vehicles/capture/expense/api/get-expense-concepts";
import { EXPENSE_CONCEPTS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";

/**
 * Loads expense concepts for the expense form buttons.
 */
export function useExpenseConcepts(enabled = true) {
  return useQuery({
    queryKey: EXPENSE_CONCEPTS_QUERY_KEY,
    queryFn: getExpenseConcepts,
    enabled,
    staleTime: 5 * 60 * 1000,
  });
}
