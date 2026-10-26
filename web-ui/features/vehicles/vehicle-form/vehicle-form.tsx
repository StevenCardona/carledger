"use client";

import { useEffect, useMemo, useRef, useState, type JSX } from "react";
import { useRouter } from "next/navigation";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { changeVehicleActivity } from "@/features/vehicles/vehicle-form/api/change-vehicle-activity";
import { createVehicle } from "@/features/vehicles/vehicle-form/api/create-vehicle";
import { updateVehicle } from "@/features/vehicles/vehicle-form/api/update-vehicle";
import { createAttachment } from "@/features/vehicles/shared/api/create-attachment";
import {
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { useVehicleFormCatalog } from "@/features/vehicles/vehicle-form/hooks/use-vehicle-form-catalog";
import {
  hasActivityChanged,
  toCreateVehicleBody,
  toFormValuesFromDetail,
  toUpdateVehicleBody,
} from "@/features/vehicles/vehicle-form/lib/map-vehicle-form";
import { VehicleFormView } from "@/features/vehicles/vehicle-form/vehicle-form.view";
import {
  emptyVehicleFormValues,
  vehicleFormSchema,
  type VehicleFormValues,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import { ApiRequestError } from "@/lib/api/api-agent";
import { APP_ROUTES } from "@/shared/layout/navigation";

interface IVehicleFormProps {
  mode: "create" | "edit";
  vehicleId?: string;
}

/**
 * Smart vehicle create/edit (UX-08): single screen on create; sections on edit.
 */
export function VehicleForm({
  mode,
  vehicleId,
}: IVehicleFormProps): JSX.Element {
  const router = useRouter();
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [hydrated, setHydrated] = useState(mode === "create");
  const [photoFile, setPhotoFile] = useState<File | null>(null);
  const [photoObjectUrl, setPhotoObjectUrl] = useState<string | null>(null);
  const prevMakeId = useRef<string | null>(null);
  const prevModelId = useRef<string | null>(null);
  const defaultServiceApplied = useRef(false);

  const detailQuery = useVehicleDetail(
    vehicleId ?? "",
    mode === "edit" && Boolean(vehicleId),
  );

  const {
    control,
    register,
    handleSubmit,
    watch,
    setValue,
    reset,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<VehicleFormValues>({
    resolver: zodResolver(vehicleFormSchema),
    defaultValues: emptyVehicleFormValues(),
    mode: "onSubmit",
  });

  const makeId = watch("makeId");
  const modelId = watch("modelId");
  const trimId = watch("trimId");
  const registrationCityId = watch("registrationCityId");
  const registrationDepartmentId = watch("registrationDepartmentId");
  const useKind = watch("useKind");
  const serviceTypeId = watch("serviceTypeId");

  const catalog = useVehicleFormCatalog(makeId, modelId);

  useEffect(() => {
    if (mode !== "edit" || !detailQuery.data || hydrated) {
      return;
    }
    const values = toFormValuesFromDetail(detailQuery.data);
    reset(values);
    prevMakeId.current = values.makeId;
    prevModelId.current = values.modelId;
    setHydrated(true);
  }, [mode, detailQuery.data, hydrated, reset]);

  useEffect(() => {
    if (mode !== "create" || defaultServiceApplied.current) {
      return;
    }
    const services = catalog.servicesQuery.data;
    if (!services?.length || serviceTypeId) {
      return;
    }
    const particular =
      services.find((item) => item.code === "particular") ?? services[0];
    if (particular) {
      setValue("serviceTypeId", particular.id, { shouldValidate: false });
      defaultServiceApplied.current = true;
    }
  }, [mode, catalog.servicesQuery.data, serviceTypeId, setValue]);

  useEffect(() => {
    if (!hydrated) {
      return;
    }
    if (prevMakeId.current === null) {
      prevMakeId.current = makeId;
      return;
    }
    if (prevMakeId.current === makeId) {
      return;
    }
    prevMakeId.current = makeId;
    setValue("modelId", "");
    setValue("trimId", "");
    if (mode === "edit") {
      setValue("fuelType", "");
    }
    prevModelId.current = "";
  }, [makeId, hydrated, setValue, mode]);

  useEffect(() => {
    if (!hydrated) {
      return;
    }
    if (prevModelId.current === null) {
      prevModelId.current = modelId;
      return;
    }
    if (prevModelId.current === modelId) {
      return;
    }
    prevModelId.current = modelId;
    setValue("trimId", "");
    if (mode === "edit") {
      setValue("fuelType", "");
    }
  }, [modelId, hydrated, setValue, mode]);

  const selectedTrim = useMemo(() => {
    const trims = catalog.trimsQuery.data ?? [];
    return trims.find((trim) => trim.id === trimId) ?? null;
  }, [catalog.trimsQuery.data, trimId]);

  useEffect(() => {
    if (!selectedTrim?.fuelType) {
      return;
    }
    setValue("fuelType", selectedTrim.fuelType);
  }, [selectedTrim, setValue]);

  useEffect(() => {
    if (!registrationCityId || registrationDepartmentId) {
      return;
    }
    const city = (catalog.citiesQuery.data ?? []).find(
      (item) => item.id === registrationCityId,
    );
    if (city?.departmentId) {
      setValue("registrationDepartmentId", city.departmentId);
    }
  }, [
    registrationCityId,
    registrationDepartmentId,
    catalog.citiesQuery.data,
    setValue,
  ]);

  useEffect(() => {
    if (useKind === "personal") {
      setValue("activityType", "personal", { shouldValidate: true });
      return;
    }
    const current = watch("activityType");
    if (current === "personal") {
      setValue("activityType", "platform", { shouldValidate: true });
    }
  }, [useKind, setValue, watch]);

  const makeName =
    catalog.makesQuery.data?.find((item) => item.id === makeId)?.name ?? "";
  const modelName =
    catalog.modelsQuery.data?.find((item) => item.id === modelId)?.name ?? "";

  const catalogStatus = useMemo(() => {
    const loading =
      catalog.classesQuery.isLoading ||
      catalog.servicesQuery.isLoading ||
      catalog.makesQuery.isLoading ||
      (mode === "edit" && detailQuery.isLoading && !hydrated);
    if (loading) {
      return "loading" as const;
    }
    if (
      catalog.classesQuery.isError ||
      catalog.servicesQuery.isError ||
      catalog.makesQuery.isError ||
      (mode === "edit" && detailQuery.isError)
    ) {
      return "error" as const;
    }
    return "success" as const;
  }, [
    catalog.classesQuery.isLoading,
    catalog.classesQuery.isError,
    catalog.servicesQuery.isLoading,
    catalog.servicesQuery.isError,
    catalog.makesQuery.isLoading,
    catalog.makesQuery.isError,
    mode,
    detailQuery.isLoading,
    detailQuery.isError,
    hydrated,
  ]);

  useEffect(() => {
    return () => {
      if (photoObjectUrl) {
        URL.revokeObjectURL(photoObjectUrl);
      }
    };
  }, [photoObjectUrl]);

  const photoPreviewUrl = photoObjectUrl ?? detailQuery.data?.photoUrl ?? null;

  const saveMutation = useMutation({
    mutationFn: async (values: VehicleFormValues) => {
      const displacementCc = selectedTrim?.displacementCc ?? null;
      const activityType =
        values.useKind === "personal" ? "personal" : values.activityType;
      const normalized: VehicleFormValues = {
        ...values,
        activityType,
        fuelType: values.fuelType.trim() || "gasoline",
      };
      let saved;
      if (mode === "create") {
        saved = await createVehicle(
          toCreateVehicleBody(normalized, displacementCc),
        );
      } else {
        if (!vehicleId || !detailQuery.data) {
          throw new Error("No se encontró el vehículo.");
        }
        saved = await updateVehicle(
          vehicleId,
          toUpdateVehicleBody(normalized, displacementCc),
        );
        if (hasActivityChanged(normalized, detailQuery.data)) {
          await changeVehicleActivity(vehicleId, {
            activityType: normalized.activityType,
            platformOrClient: normalized.platformOrClient.trim() || null,
            startedOn: normalized.activityStartedOn,
          });
        }
      }
      if (photoFile) {
        await createAttachment(saved.id, photoFile, "vehicle_photo");
      }
      return saved;
    },
  });

  async function onSubmit(values: VehicleFormValues): Promise<void> {
    setSubmitError(null);
    try {
      const result = await saveMutation.mutateAsync(values);
      await queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY });
      await queryClient.invalidateQueries({
        queryKey: VEHICLE_DETAIL_QUERY_KEY,
      });
      toast.success(
        mode === "create" ? "Vehículo creado" : "Vehículo actualizado",
      );
      router.push(`${APP_ROUTES.vehicles}/${result.id}`);
    } catch (error) {
      if (
        error instanceof ApiRequestError &&
        error.code === "PLATE_ALREADY_EXISTS"
      ) {
        setError("plate", {
          type: "server",
          message: "Ya existe un vehículo activo con esta placa.",
        });
        setSubmitError("Corrige la placa e intenta de nuevo.");
        return;
      }
      setSubmitError(
        error instanceof Error
          ? error.message
          : "No se pudo guardar el vehículo.",
      );
    }
  }

  const cancelHref =
    mode === "edit" && vehicleId
      ? `${APP_ROUTES.vehicles}/${vehicleId}`
      : APP_ROUTES.vehicles;

  return (
    <VehicleFormView
      mode={mode}
      control={control}
      register={register}
      watch={watch}
      errors={errors}
      setValue={(name, value) => {
        setValue(name, value as never, { shouldValidate: true });
      }}
      classes={catalog.classesQuery.data ?? []}
      services={catalog.servicesQuery.data ?? []}
      makes={catalog.makesQuery.data ?? []}
      models={catalog.modelsQuery.data ?? []}
      trims={catalog.trimsQuery.data ?? []}
      cities={catalog.citiesQuery.data ?? []}
      catalogStatus={catalogStatus}
      catalogErrorMessage={
        catalog.classesQuery.error?.message ??
        catalog.makesQuery.error?.message ??
        detailQuery.error?.message
      }
      onRetryCatalog={() => {
        void catalog.classesQuery.refetch();
        void catalog.servicesQuery.refetch();
        void catalog.makesQuery.refetch();
        if (mode === "edit") {
          void detailQuery.refetch();
        }
      }}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      onCancelHref={cancelHref}
      selectedTrim={selectedTrim}
      makeName={makeName}
      modelName={modelName}
      photoPreviewUrl={photoPreviewUrl}
      photoError={
        typeof errors.photoFile?.message === "string"
          ? errors.photoFile.message
          : null
      }
      onPhotoChange={(file) => {
        setPhotoFile(file);
        setValue("photoFile", file ?? undefined, { shouldValidate: true });
        setPhotoObjectUrl((previous) => {
          if (previous) {
            URL.revokeObjectURL(previous);
          }
          return file ? URL.createObjectURL(file) : null;
        });
      }}
    />
  );
}
