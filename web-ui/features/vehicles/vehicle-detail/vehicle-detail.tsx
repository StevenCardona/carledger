"use client";

import { useCallback, useEffect, useMemo, useState, type JSX } from "react";
import { useSearchParams } from "next/navigation";
import { isAxiosError } from "axios";

import {
  EMPTY_VEHICLE_DETAIL,
  SAMPLE_VEHICLE_DETAIL,
} from "@/features/vehicles/vehicle-detail/constants/sample-vehicle-detail";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import type {
  IVehicleDetailHeader,
  VehicleDetailEventFilter,
  VehicleDetailPreview,
  VehicleDetailSectionId,
} from "@/features/vehicles/types/vehicle-detail";
import {
  VehicleDetailView,
  type VehicleDetailStatus,
} from "@/features/vehicles/vehicle-detail/vehicle-detail.view";

export interface IVehicleDetailProps {
  vehicleId: string;
}

function resolvePreview(raw: string | null): VehicleDetailPreview {
  if (
    raw === "empty" ||
    raw === "error" ||
    raw === "not_found" ||
    raw === "sample"
  ) {
    return raw;
  }
  return "default";
}

function fuelTypeLabel(fuelType: string | null): string {
  if (!fuelType) {
    return "Combustible no indicado";
  }
  const normalized = fuelType.toLowerCase();
  if (normalized === "gasoline" || normalized === "gasolina") {
    return "Gasolina corriente";
  }
  if (normalized === "diesel") {
    return "Diésel";
  }
  if (normalized === "electric") {
    return "Eléctrico";
  }
  if (normalized === "hybrid") {
    return "Híbrido";
  }
  return fuelType;
}

function mapApiHeader(
  vehicle: {
    id: string;
    displayName: string;
    plate: string;
    modelYear: number;
    currentOdometer: number;
    fuelType: string | null;
    status: string;
    verificationStatus: string;
  },
): IVehicleDetailHeader {
  return {
    id: vehicle.id,
    displayName: vehicle.displayName,
    plate: vehicle.plate,
    modelYear: vehicle.modelYear,
    currentOdometer: vehicle.currentOdometer,
    fuelTypeLabel: fuelTypeLabel(vehicle.fuelType),
    statusLabel: vehicle.status === "active" ? "Activo" : vehicle.status,
    statusTone: vehicle.status === "active" ? "success" : "muted",
    verified: vehicle.verificationStatus === "verified",
  };
}

/**
 * Smart vehicle detail: wires header to GET /vehicles/{id}; sections use sample data.
 */
export function VehicleDetail({ vehicleId }: IVehicleDetailProps): JSX.Element {
  const searchParams = useSearchParams();
  const preview = resolvePreview(searchParams.get("preview"));
  const useLiveApi = preview === "default";
  const useSampleOnly =
    preview === "sample" || preview === "empty" || preview === "error";

  const query = useVehicleDetail(vehicleId, useLiveApi);

  const [status, setStatus] = useState<VehicleDetailStatus>("loading");
  const [activeSection, setActiveSection] =
    useState<VehicleDetailSectionId>("summary");
  const [eventFilter, setEventFilter] =
    useState<VehicleDetailEventFilter>("all");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [reloadToken, setReloadToken] = useState(0);

  const sample = useMemo(() => {
    if (preview === "empty") {
      return {
        ...EMPTY_VEHICLE_DETAIL,
        header: { ...EMPTY_VEHICLE_DETAIL.header, id: vehicleId },
      };
    }
    return {
      ...SAMPLE_VEHICLE_DETAIL,
      header: { ...SAMPLE_VEHICLE_DETAIL.header, id: vehicleId },
    };
  }, [preview, vehicleId]);

  const header = useMemo((): IVehicleDetailHeader | null => {
    if (preview === "not_found") {
      return null;
    }
    if (useSampleOnly) {
      return sample.header;
    }
    if (query.data) {
      return mapApiHeader(query.data);
    }
    return null;
  }, [preview, query.data, sample.header, useSampleOnly]);

  const filteredEvents = useMemo(() => {
    if (eventFilter === "all") {
      return sample.events;
    }
    return sample.events.filter((event) => event.filter === eventFilter);
  }, [eventFilter, sample.events]);

  useEffect(() => {
    if (preview === "not_found") {
      setStatus("not_found");
      return;
    }

    if (preview === "sample") {
      setStatus("success");
      return;
    }

    if (preview === "empty") {
      setStatus("empty_sections");
      return;
    }

    if (preview === "error") {
      setStatus("loading");
      setErrorMessage(undefined);
      const timer = window.setTimeout(() => {
        if (!autoRetryDone) {
          setStatus("error_retry");
          setErrorMessage("Fallo de red simulado. Reintentando…");
          window.setTimeout(() => {
            setAutoRetryDone(true);
            setStatus("error");
            setErrorMessage(
              "No se pudo cargar el detalle después del reintento automático.",
            );
          }, 900);
          return;
        }
        setStatus("error");
        setErrorMessage(
          "No se pudo cargar el detalle después del reintento automático.",
        );
      }, 450);
      return () => window.clearTimeout(timer);
    }

    if (query.isLoading || query.isFetching) {
      setStatus("loading");
      return;
    }

    if (query.isError) {
      const notFound =
        isAxiosError(query.error) && query.error.response?.status === 404;
      if (notFound) {
        setStatus("not_found");
        return;
      }
      setStatus("error");
      setErrorMessage(
        query.error instanceof Error
          ? query.error.message
          : "No se pudo cargar el vehículo.",
      );
      return;
    }

    if (query.isSuccess) {
      setStatus("success");
      setErrorMessage(undefined);
    }
  }, [
    autoRetryDone,
    preview,
    query.error,
    query.isError,
    query.isFetching,
    query.isLoading,
    query.isSuccess,
    reloadToken,
  ]);

  const onRetry = useCallback(() => {
    setAutoRetryDone(false);
    setReloadToken((token) => token + 1);
    if (useLiveApi) {
      void query.refetch();
    }
  }, [query, useLiveApi]);

  return (
    <VehicleDetailView
      status={status}
      vehicleId={vehicleId}
      header={header}
      sample={sample}
      activeSection={activeSection}
      onSectionChange={setActiveSection}
      eventFilter={eventFilter}
      onEventFilterChange={setEventFilter}
      filteredEvents={filteredEvents}
      onRetry={onRetry}
      errorMessage={errorMessage}
    />
  );
}
