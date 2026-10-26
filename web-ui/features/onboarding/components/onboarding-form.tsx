"use client";

import { useMemo, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm, useWatch } from "react-hook-form";

import { OnboardingFormView } from "@/features/onboarding/components/onboarding-form.view";
import { useCatalogCities } from "@/features/onboarding/hooks/use-catalog-cities";
import { useUpdateCurrentUser } from "@/features/onboarding/hooks/use-update-current-user";
import {
  toCityOptionsForDepartment,
  toDepartmentOptions,
} from "@/features/onboarding/types/catalog-city";
import {
  onboardingFormSchema,
  type OnboardingFormValues,
} from "@/features/onboarding/types/onboarding-form-schema";

interface IOnboardingFormProps {
  onCompleted: () => void;
}

/**
 * Smart onboarding form: RHF + Zod + catalog cities + PUT /users/me.
 */
export function OnboardingForm({
  onCompleted,
}: IOnboardingFormProps): JSX.Element {
  const citiesQuery = useCatalogCities();
  const mutation = useUpdateCurrentUser();
  const {
    control,
    register,
    handleSubmit,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<OnboardingFormValues>({
    resolver: zodResolver(onboardingFormSchema),
    defaultValues: {
      departmentId: "",
      cityId: "",
      phone: "",
      dataConsentGranted: false,
      consentAggregateGranted: false,
    },
  });

  const departmentId = useWatch({ control, name: "departmentId" }) ?? "";

  const departmentOptions = useMemo(
    () => toDepartmentOptions(citiesQuery.data ?? []),
    [citiesQuery.data],
  );

  const cityOptions = useMemo(
    () => toCityOptionsForDepartment(citiesQuery.data ?? [], departmentId),
    [citiesQuery.data, departmentId],
  );

  const citiesStatus = useMemo(() => {
    if (citiesQuery.isLoading || citiesQuery.isFetching) {
      return "loading" as const;
    }
    if (citiesQuery.isError) {
      return "error" as const;
    }
    if ((citiesQuery.data ?? []).length === 0) {
      return "empty" as const;
    }
    return "success" as const;
  }, [
    citiesQuery.isLoading,
    citiesQuery.isFetching,
    citiesQuery.isError,
    citiesQuery.data,
  ]);

  async function onSubmit(values: OnboardingFormValues): Promise<void> {
    const phone = values.phone?.trim();
    const profile = await mutation.mutateAsync({
      cityId: values.cityId,
      phone: phone ? phone : undefined,
      dataConsentGranted: true,
      consentAggregateGranted: values.consentAggregateGranted === true,
    });
    if (profile.profileComplete) {
      onCompleted();
    }
  }

  const submitError =
    mutation.error?.message ??
    (mutation.isError
      ? "No se pudo guardar el perfil. Intenta de nuevo."
      : null);

  return (
    <OnboardingFormView
      departments={departmentOptions}
      cities={cityOptions}
      citiesStatus={citiesStatus}
      citiesErrorMessage={citiesQuery.error?.message}
      onRetryCities={() => {
        void citiesQuery.refetch();
      }}
      control={control}
      register={register}
      handleSubmit={handleSubmit}
      errors={errors}
      isSubmitting={isSubmitting || mutation.isPending}
      submitError={submitError}
      onDepartmentChange={() => {
        setValue("cityId", "", { shouldValidate: false, shouldDirty: true });
      }}
      onSubmit={(values) => {
        void onSubmit(values);
      }}
    />
  );
}
