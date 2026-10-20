export const VEHICLES_QUERY_KEY = ["vehicles"] as const;

export const VEHICLE_DETAIL_QUERY_KEY = ["vehicles", "detail"] as const;

export const VEHICLE_EXPENSES_QUERY_KEY = ["vehicles", "expenses"] as const;

export const VEHICLE_INCOMES_QUERY_KEY = ["vehicles", "incomes"] as const;

export const VEHICLE_SUMMARY_QUERY_KEY = ["vehicles", "summary"] as const;

export const VEHICLE_ACTIVITIES_QUERY_KEY = ["vehicles", "activities"] as const;

export const VEHICLE_REMINDERS_QUERY_KEY = ["vehicles", "reminders"] as const;

export const VEHICLE_RECURRING_COSTS_QUERY_KEY = [
  "vehicles",
  "recurring-costs",
] as const;

export const VEHICLE_FUEL_LOGS_QUERY_KEY = ["vehicles", "fuel-logs"] as const;

export const VEHICLE_ATTACHMENTS_QUERY_KEY = [
  "vehicles",
  "attachments",
] as const;

/** Single attachment metadata + signed URL (preview modal). */
export const ATTACHMENT_QUERY_KEY = ["attachment"] as const;

export const EXPENSE_CATEGORIES_QUERY_KEY = [
  "catalog",
  "expense-categories",
] as const;
