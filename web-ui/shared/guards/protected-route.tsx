"use client";

import type { JSX, ReactNode } from "react";
import { useAuth } from "@clerk/nextjs";
import { useRouter } from "next/navigation";
import { useEffect } from "react";

import { Skeleton } from "@/shared/components/ui/skeleton";

interface IProtectedRouteProps {
  children: ReactNode;
}

/**
 * Client auth gate. Redirects to sign-in when there is no Clerk session.
 */
export function ProtectedRoute({
  children,
}: IProtectedRouteProps): JSX.Element {
  const { isLoaded, isSignedIn } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (isLoaded && !isSignedIn) {
      router.replace("/sign-in");
    }
  }, [isLoaded, isSignedIn, router]);

  if (!isLoaded) {
    return (
      <div className="flex min-h-screen flex-col gap-4 bg-surface-page p-6">
        <Skeleton className="h-10 w-48" />
        <Skeleton className="h-64 w-full" />
      </div>
    );
  }

  if (!isSignedIn) {
    return (
      <div className="flex min-h-screen flex-col gap-4 bg-surface-page p-6">
        <Skeleton className="h-10 w-48" />
        <Skeleton className="h-64 w-full" />
      </div>
    );
  }

  return <>{children}</>;
}
