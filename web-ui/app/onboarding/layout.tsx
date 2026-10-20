import type { JSX, ReactNode } from "react";

import { ApiProvider } from "@/lib/api/api-context";
import { ProtectedRoute } from "@/shared/guards/protected-route";

export const instant = false;

interface IOnboardingLayoutProps {
  children: ReactNode;
}

/**
 * Authenticated onboarding segment without the main app shell navigation.
 */
export default function OnboardingLayout({
  children,
}: IOnboardingLayoutProps): JSX.Element {
  return (
    <ApiProvider>
      <ProtectedRoute>{children}</ProtectedRoute>
    </ApiProvider>
  );
}
