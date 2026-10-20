"use client";

import { useCallback, useEffect, useMemo, useState, type JSX } from "react";
import { useSearchParams } from "next/navigation";

import {
  SAMPLE_EXPIRING_DOCUMENTS,
  SAMPLE_VEHICLES,
} from "@/features/vehicles/vehicle-list/constants/sample-vehicles";
import type { IVehicleListItem } from "@/features/vehicles/types/vehicle-list-item";
import {
  resolveVehicleListPreview,
  VEHICLE_FILTER_ALL,
  VEHICLE_FILTER_CAR,
  VEHICLE_FILTER_MOTO,
  VEHICLE_FILTER_TRUCK,
  type VehicleListSortValue,
} from "@/features/vehicles/types/vehicle-list";
import {
  VehicleListView,
  type VehicleListStatus,
} from "@/features/vehicles/vehicle-list/vehicle-list.view";

/**
 * Smart vehicles list: sample data, client filters, and preview states.
 * Wire to GET /vehicles in a later step (web-services-04).
 */
export function VehicleList(): JSX.Element {
  const searchParams = useSearchParams();
  const preview = resolveVehicleListPreview(searchParams.get("preview"));

  const [status, setStatus] = useState<VehicleListStatus>("loading");
  const [selectedFilter, setSelectedFilter] = useState<string>(VEHICLE_FILTER_ALL);
  const [sortValue, setSortValue] =
    useState<VehicleListSortValue>("profit_desc");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [reloadToken, setReloadToken] = useState(0);

  useEffect(() => {
    let cancelled = false;
    setStatus("loading");
    setErrorMessage(undefined);

    const timer = window.setTimeout(() => {
      if (cancelled) {
        return;
      }

      if (preview === "empty") {
        setStatus("empty");
        return;
      }

      if (preview === "error") {
        if (!autoRetryDone) {
          setStatus("error_retry");
          setErrorMessage("Fallo de red simulado. Reintentando…");
          window.setTimeout(() => {
            if (!cancelled) {
              setAutoRetryDone(true);
              setStatus("error");
              setErrorMessage(
                "No se pudo cargar la lista después del reintento automático.",
              );
            }
          }, 900);
          return;
        }

        setStatus("error");
        setErrorMessage(
          "No se pudo cargar la lista después del reintento automático.",
        );
        return;
      }

      setStatus("success");
    }, 450);

    return () => {
      cancelled = true;
      window.clearTimeout(timer);
    };
  }, [preview, autoRetryDone, reloadToken]);

  useEffect(() => {
    setAutoRetryDone(false);
  }, [preview]);

  const handleRetry = useCallback(() => {
    setAutoRetryDone(false);
    setReloadToken((value) => value + 1);
  }, []);

  const sourceVehicles = useMemo(
    () => (preview === "empty" ? [] : [...SAMPLE_VEHICLES]),
    [preview],
  );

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
    return {
      expenses,
      incomes,
      profit: incomes - expenses,
      expiringDocuments: SAMPLE_EXPIRING_DOCUMENTS,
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
