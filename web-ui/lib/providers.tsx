"use client";

import type { JSX, ReactNode } from "react";
import { ClerkProvider } from "@clerk/nextjs";

import { clerkAppearance } from "@/lib/clerk/appearance";
import { clerkLocalization } from "@/lib/clerk/localization";
import { Toaster } from "@/shared/components/ui/sonner";

interface IAppProvidersProps {
  children: ReactNode;
}

/**
 * Root client providers: Clerk with Appearance. ApiContext mounts under (app).
 */
export function AppProviders({ children }: IAppProvidersProps): JSX.Element {
  return (
    <ClerkProvider
      appearance={clerkAppearance}
      localization={clerkLocalization}
    >
      {children}
      <Toaster richColors position="top-center" />
    </ClerkProvider>
  );
}
