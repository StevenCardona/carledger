"use client";

import type { JSX } from "react";
import { UserButton } from "@clerk/nextjs";
import { useRouter } from "next/navigation";
import { useEffect } from "react";

import { OnboardingForm } from "@/features/onboarding/components/onboarding-form";
import { useCurrentUser } from "@/features/onboarding/hooks/use-current-user";
import { OnboardingScreenView } from "@/features/onboarding/onboarding-screen.view";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";

/**
 * Post-login gate content: load profile, show form when incomplete.
 */
export function OnboardingScreen(): JSX.Element {
  const router = useRouter();
  const { data, isLoading, isError, error, refetch, isFetching } =
    useCurrentUser();

  useEffect(() => {
    if (data?.profileComplete) {
      router.replace(APP_ROUTES.home);
    }
  }, [data?.profileComplete, router]);

  const accountSlot = (
    <UserButton
      appearance={{
        elements: {
          userButtonPopoverCard: "shadow-md",
        },
      }}
    />
  );

  if (isLoading || data?.profileComplete) {
    return (
      <OnboardingScreenView accountSlot={accountSlot}>
        <div className="mx-auto w-full max-w-md space-y-4">
          <Skeleton className="h-8 w-48" />
          <Skeleton className="h-64 w-full rounded-2xl" />
        </div>
      </OnboardingScreenView>
    );
  }

  if (isError) {
    return (
      <OnboardingScreenView accountSlot={accountSlot}>
        <div className="mx-auto w-full max-w-md">
          <QueryErrorState
            title="No se pudo cargar tu perfil"
            message={
              error.message
              || "No se pudo cargar tu perfil. Inténtalo de nuevo."
            }
            onRetry={() => {
              void refetch();
            }}
            retryLabel="Reintentar"
            isRetrying={isFetching}
          />
        </div>
      </OnboardingScreenView>
    );
  }

  return (
    <OnboardingScreenView accountSlot={accountSlot}>
      <OnboardingForm
        onCompleted={() => {
          router.replace(APP_ROUTES.home);
        }}
      />
    </OnboardingScreenView>
  );
}
