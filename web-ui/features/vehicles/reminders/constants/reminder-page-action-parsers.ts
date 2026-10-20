"use client";

import { parseAsStringLiteral } from "nuqs";

import { REMINDER_PAGE_ACTIONS } from "@/features/vehicles/reminders/constants/reminder-page-actions";

/** nuqs parser for `?action=` on vehicle reminders (client only). */
export const reminderPageActionParser =
  parseAsStringLiteral(REMINDER_PAGE_ACTIONS);
