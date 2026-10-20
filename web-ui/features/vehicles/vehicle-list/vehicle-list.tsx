"use client";

import { useMemo, useState, type JSX } from "react";

import { useVehicles } from "@/features/vehicles/shared/hooks/use-vehicles";
import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import {
  VEHICLE_FILTER_ALL,
  VEHICLE_FILTER_CAR,
  VEHICLE_FILTER_MOTO,
  VEHICLE_FILTER_TRUCK,
  type VehicleListSortValue,
} from "@/features/vehicles/vehicle-list/types/vehicle-list";
import { VehicleListView } from "@/features/vehicles/vehicle-list/vehicle-list.view";
import { useAutoRetryQueryStatus } from "@/shared/hooks/use-auto-retry-query-status";

/**
 * Smart vehicles list: GET /vehicles, client filters, empty and error from API.
 */
export function VehicleList(): JSX.Element {
  const query = useVehicles(true);
  const { status, errorMessage, onRetry } = useAutoRetryQueryStatus(query);

  const [selectedFilter, setSelectedFilter] = useState<string>(VEHICLE_FILTER_ALL);
  const [sortValue, setSortValue] =
    useState<VehicleListSortValue>("profit_desc");

  const sourceVehicles = query.data ?? [];

  const filterOptions = useMemo(() => {
    const cars = sourceVehicles.filter((item) => item.classGroup === "car");
    const motos = sourceVehicles.filter((item) => item.classGroup === "moto");
    const trucks = sourceVehicles.filter((item) => item.classGroup === "truck");

    return [
      {
        id: VEHICLE_FILTER_ALL,
        label: "Todos",
        count: sourceVehicles.length,
      },
      { id: VEHICLE_FILTER_CAR, label: "Carros", count: cars.length },
      { id: VEHICLE_FILTER_MOTO, label: "Motos", count: motos.length },
      { id: VEHICLE_FILTER_TRUCK, label: "Camiones", count: trucks.length },
    ] as const;
  }, [sourceVehicles]);

  const visibleVehicles = useMemo(() => {
    let list: IVehicleListItem[] = sourceVehicles;
    if (selectedFilter !== VEHICLE_FILTER_ALL) {
      list = list.filter((item) => item.classGroup === selectedFilter);
    }

    const sorted = [...list].sort((a, b) =>
      sortValue === "profit_desc"
        ? b.monthProfit - a.monthProfit
        : a.monthProfit - b.monthProfit,
    );
    return sorted;
  }, [sourceVehicles, selectedFilter, sortValue]);

  const totals = useMemo(() => {
    const expenses = sourceVehicles.reduce(
      (sum, item) => sum + item.monthExpense,
      0,
    );
    const incomes = sourceVehicles.reduce(
      (sum, item) => sum + item.monthIncome,
      0,
    );
    const expiringDocuments = sourceVehicles.reduce(
      (sum, item) => sum + item.upcomingReminderCount,
      0,
    );
    return {
      expenses,
      incomes,
      profit: incomes - expenses,
      expiringDocuments,
    };
  }, [sourceVehicles]);

  return (
    <VehicleListView
      status={status}
      vehicles={visibleVehicles}
      filterOptions={filterOptions}
      selectedFilter={selectedFilter}
      onFilterChange={setSelectedFilter}
      sortValue={sortValue}
      onSortChange={setSortValue}
      totals={totals}
      onRetry={onRetry}
      errorMessage={errorMessage}
    />
  );
}
