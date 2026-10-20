/** Opens the add-reminder dialog on the vehicle reminders route. */
export const REMINDER_PAGE_ACTION_ADD = "add-reminder" as const;

/** Opens the add-recurring-cost dialog on the vehicle reminders route. */
export const REMINDER_PAGE_ACTION_ADD_COST = "add-recurring-cost" as const;

export const REMINDER_PAGE_ACTIONS = [
  REMINDER_PAGE_ACTION_ADD,
  REMINDER_PAGE_ACTION_ADD_COST,
] as const;

export type ReminderPageAction = (typeof REMINDER_PAGE_ACTIONS)[number];

export const REMINDER_PAGE_ACTION_QUERY_KEY = "action" as const;
