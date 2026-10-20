"use client";

import { parseAsStringLiteral } from "nuqs";

import { VEHICLE_ACTIONS } from "@/features/vehicles/shared/constants/vehicle-actions";

/** nuqs parser for `?action=` on vehicle detail (client only). */
export const vehicleActionParser = parseAsStringLiteral(VEHICLE_ACTIONS);
