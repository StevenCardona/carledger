/** Days before a due date to show it as "Por vencer" (D-31). The API accepts only these. */
export const alertLeadDayOptions = [5, 10, 15, 20] as const

/** Preselected in onboarding; also the API's value for a new user. */
export const defaultAlertLeadDays = 15
