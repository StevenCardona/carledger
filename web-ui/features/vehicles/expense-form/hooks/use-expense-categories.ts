"use client";

import { useQuery } from "@tanstack/react-query";

import { getExpenseCategories } from "@/features/vehicles/api/get-expense-categories";
import { EXPENSE_CATEGORIES_QUERY_KEY } from "@/features/vehicles/constants/query-keys";

/**
 * Loads expense categories for the expense form select.
 */
export function useExpenseCategories(enabled = true) {
  return useQuery({
    queryKey: EXPENSE_CATEGORIES_QUERY_KEY,
    queryFn: getExpenseCategories,
    enabled,
    staleTime: 5 * 60 * 1000,
  });
}
