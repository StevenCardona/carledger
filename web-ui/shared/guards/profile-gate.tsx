"use client";

import type { JSX, ReactNode } from "react";
import { useRouter } from "next/navigation";
import { useEffect } from "react";

import { useCurrentUser } from "@/features/onboarding/hooks/use-current-user";
import { Button } from "@/shared/components/ui/button";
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
      <div className="flex min-h-screen flex-col items-center justify-center gap-4 bg-surface-page p-6">
        <p className="max-w-md text-center text-sm text-destructive" role="alert">
          {error.message || "No se pudo verificar tu perfil."}
        </p>
        <Button
          type="button"
          onClick={() => {
            void refetch();
          }}
          disabled={isFetching}
        >
          {isFetching ? "Reintentando…" : "Reintentar"}
        </Button>
      </div>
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
