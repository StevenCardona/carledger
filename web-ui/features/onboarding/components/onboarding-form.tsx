"use client";

import { useMemo, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";

import { OnboardingFormView } from "@/features/onboarding/components/onboarding-form.view";
import { useCatalogCities } from "@/features/onboarding/hooks/use-catalog-cities";
import { useUpdateCurrentUser } from "@/features/onboarding/hooks/use-update-current-user";
import { toOnboardingCityOption } from "@/features/onboarding/types/catalog-city";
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
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<OnboardingFormValues>({
    resolver: zodResolver(onboardingFormSchema),
    defaultValues: {
      cityId: "",
      phone: "",
      dataConsentGranted: false,
    },
  });

  const cityOptions = useMemo(
    () => (citiesQuery.data ?? []).map(toOnboardingCityOption),
    [citiesQuery.data],
  );

  const citiesStatus = useMemo(() => {
    if (citiesQuery.isLoading || citiesQuery.isFetching) {
      return "loading" as const;
    }
    if (citiesQuery.isError) {
      return "error" as const;
    }
    if (cityOptions.length === 0) {
      return "empty" as const;
    }
    return "success" as const;
  }, [
    citiesQuery.isLoading,
    citiesQuery.isFetching,
    citiesQuery.isError,
    cityOptions.length,
  ]);

  async function onSubmit(values: OnboardingFormValues): Promise<void> {
    const phone = values.phone?.trim();
    const profile = await mutation.mutateAsync({
      cityId: values.cityId,
      phone: phone ? phone : undefined,
      dataConsentGranted: true,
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
      cities={cityOptions}
      citiesStatus={citiesStatus}
      citiesErrorMessage={citiesQuery.error?.message}
      onRetryCities={() => {
        void citiesQuery.refetch();
      }}
      register={register}
      handleSubmit={handleSubmit}
      errors={errors}
      isSubmitting={isSubmitting || mutation.isPending}
      submitError={submitError}
      onSubmit={(values) => {
        void onSubmit(values);
      }}
    />
  );
}
