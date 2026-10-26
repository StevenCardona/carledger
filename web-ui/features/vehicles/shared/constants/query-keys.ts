export const VEHICLES_QUERY_KEY = ["vehicles"] as const;

export const VEHICLE_DETAIL_QUERY_KEY = ["vehicles", "detail"] as const;

export const VEHICLE_EXPENSES_QUERY_KEY = ["vehicles", "expenses"] as const;

export const VEHICLE_INCOMES_QUERY_KEY = ["vehicles", "incomes"] as const;

export const VEHICLE_SUMMARY_QUERY_KEY = ["vehicles", "summary"] as const;

export const VEHICLE_ACTIVITIES_QUERY_KEY = ["vehicles", "activities"] as const;

export const VEHICLE_PENDING_ITEMS_QUERY_KEY = [
  "vehicles",
  "pending-items",
] as const;

export const UPCOMING_PENDING_ITEMS_QUERY_KEY = [
  "pending-items",
  "upcoming",
] as const;

export const VEHICLE_FUEL_LOGS_QUERY_KEY = ["vehicles", "fuel-logs"] as const;

export const VEHICLE_ATTACHMENTS_QUERY_KEY = [
  "vehicles",
  "attachments",
] as const;

/** Single attachment metadata + signed URL (preview modal). */
export const ATTACHMENT_QUERY_KEY = ["attachment"] as const;

export const EXPENSE_CONCEPTS_QUERY_KEY = [
  "catalog",
  "expense-concepts",
] as const;

/** @deprecated Prefer EXPENSE_CONCEPTS_QUERY_KEY */
export const EXPENSE_CATEGORIES_QUERY_KEY = [
  "catalog",
  "expense-categories",
] as const;

/** @deprecated Reminders removed; pending-items replace them. */
export const VEHICLE_REMINDERS_QUERY_KEY = [
  "vehicles",
  "reminders",
] as const;

/** @deprecated Recurring costs removed; pending-items replace them. */
export const VEHICLE_RECURRING_COSTS_QUERY_KEY = [
  "vehicles",
  "recurring-costs",
] as const;

export const VEHICLE_POLICIES_QUERY_KEY = ["vehicles", "policies"] as const;

export const VEHICLE_EVENTS_QUERY_KEY = ["vehicles", "events"] as const;

export const VEHICLE_ANNUAL_COST_QUERY_KEY = [
  "vehicles",
  "annual-cost",
] as const;

export const VEHICLE_INCOME_SCHEDULES_QUERY_KEY = [
  "vehicles",
  "income-schedules",
] as const;

export const DASHBOARD_QUERY_KEY = ["dashboard"] as const;

export const MOVEMENTS_QUERY_KEY = ["movements"] as const;
