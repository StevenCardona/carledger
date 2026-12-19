"use client";

import type { JSX, ReactNode } from "react";
import { useRouter } from "next/navigation";
import { useEffect } from "react";

import { useCurrentUser } from "@/features/onboarding/hooks/use-current-user";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";

interface IProfileGateProps {
  children: ReactNode;
}

/**
 * Blocks authenticated app routes until the domain profile is complete.
 * Redirects to onboarding when city or consent is missing.
 */
export function ProfileGate({ children }: IProfileGateProps): JSX.Element {
  const router = useRouter();
  const { data, isLoading, isError, error, refetch, isFetching } =
    useCurrentUser();

  useEffect(() => {
    if (data && !data.profileComplete) {
      router.replace(APP_ROUTES.onboarding);
    }
  }, [data, router]);

  if (isLoading) {
    return (
      <div className="flex min-h-screen flex-col gap-4 bg-surface-page p-6">
        <Skeleton className="h-10 w-48" />
        <Skeleton className="h-64 w-full" />
      </div>
    );
  }

  if (isError) {
    return (
      <QueryErrorState
        variant="page"
        title="No se pudo cargar tu sesión"
        message={
          error.message || "No se pudo verificar tu perfil. Inténtalo de nuevo."
        }
        onRetry={() => {
          void refetch();
        }}
        retryLabel="Reintentar"
        isRetrying={isFetching}
      />
    );
  }

  if (!data?.profileComplete) {
    return (
      <div className="flex min-h-screen flex-col gap-4 bg-surface-page p-6">
        <Skeleton className="h-10 w-48" />
        <Skeleton className="h-64 w-full" />
      </div>
    );
  }

  return <>{children}</>;
}
