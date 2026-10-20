"use client";

import {
  parseAsInteger,
  parseAsString,
  parseAsStringLiteral,
} from "nuqs";

import { colombiaParts } from "@/features/vehicles/reports/lib/colombia-period";

const PERIOD_MODES = ["month", "year"] as const;

const today = colombiaParts();

/** Selected vehicle id in `/reports`. */
export const reportVehicleIdParser = parseAsString;

/** Month vs year period mode. */
export const reportPeriodModeParser = parseAsStringLiteral(PERIOD_MODES).withDefault(
  "month",
);

/** Calendar year for the report. */
export const reportYearParser = parseAsInteger.withDefault(today.year);

/** Calendar month (1–12) when mode is month. */
export const reportMonthParser = parseAsInteger.withDefault(today.month);
