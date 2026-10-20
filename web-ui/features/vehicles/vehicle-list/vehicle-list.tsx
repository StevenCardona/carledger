"use client";

import { useCallback, useEffect, useMemo, useState, type JSX } from "react";

import { useVehicles } from "@/features/vehicles/shared/hooks/use-vehicles";
import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import {
  VEHICLE_FILTER_ALL,
  VEHICLE_FILTER_CAR,
  VEHICLE_FILTER_MOTO,
  VEHICLE_FILTER_TRUCK,
  type VehicleListSortValue,
} from "@/features/vehicles/vehicle-list/types/vehicle-list";
import {
  VehicleListView,
  type VehicleListStatus,
} from "@/features/vehicles/vehicle-list/vehicle-list.view";

/**
 * Smart vehicles list: GET /vehicles, client filters, empty and error from API.
 */
export function VehicleList(): JSX.Element {
  const query = useVehicles(true);

  const [status, setStatus] = useState<VehicleListStatus>("loading");
  const [selectedFilter, setSelectedFilter] = useState<string>(VEHICLE_FILTER_ALL);
  const [sortValue, setSortValue] =
    useState<VehicleListSortValue>("profit_desc");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [reloadToken, setReloadToken] = useState(0);

  useEffect(() => {
    if (query.isLoading || (query.isFetching && !query.data)) {
      setStatus("loading");
      return;
    }

    if (query.isError) {
      if (!autoRetryDone) {
        setStatus("error_retry");
        setErrorMessage(
          query.error instanceof Error
            ? query.error.message
            : "Reintentando automáticamente…",
        );
        const timer = window.setTimeout(() => {
          setAutoRetryDone(true);
          void query.refetch();
        }, 900);
        return () => window.clearTimeout(timer);
      }
      setStatus("error");
      setErrorMessage(
        query.error instanceof Error
          ? query.error.message
          : "No se pudo cargar la lista.",
      );
      return;
    }

    if (query.isSuccess) {
      setAutoRetryDone(false);
      setStatus(query.data.length === 0 ? "empty" : "success");
      setErrorMessage(undefined);
    }
  }, [
    autoRetryDone,
    query,
    query.data,
    query.error,
    query.isError,
    query.isFetching,
    query.isLoading,
    query.isSuccess,
    reloadToken,
  ]);

  const handleRetry = useCallback(() => {
    setAutoRetryDone(false);
    setReloadToken((value) => value + 1);
    void query.refetch();
  }, [query]);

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
      onRetry={handleRetry}
      errorMessage={errorMessage}
    />
  );
}
