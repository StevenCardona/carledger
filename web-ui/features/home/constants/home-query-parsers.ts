"use client";

import {
  parseAsInteger,
  parseAsString,
  parseAsStringLiteral,
} from "nuqs";

import { colombiaParts } from "@/features/vehicles/shared/lib/colombia-period";

const PERIOD_MODES = ["month", "year"] as const;

const today = colombiaParts();

/** Sentinel for fleet-wide home dashboard. */
export const HOME_FLEET_SCOPE = "all";

/** Selected vehicle id, or `all` for the whole fleet. */
export const homeVehicleIdParser = parseAsString.withDefault(HOME_FLEET_SCOPE);

/** Month vs year period mode. */
export const homePeriodModeParser = parseAsStringLiteral(PERIOD_MODES).withDefault(
  "month",
);

/** Calendar year for the dashboard. */
export const homeYearParser = parseAsInteger.withDefault(today.year);

/** Calendar month (1–12) when mode is month. */
export const homeMonthParser = parseAsInteger.withDefault(today.month);
