import type { JSX, ReactNode } from "react";

import { ApiProvider } from "@/lib/api/api-context";
import { ProfileGate } from "@/shared/guards/profile-gate";
import { ProtectedRoute } from "@/shared/guards/protected-route";
import { AppShell } from "@/shared/layout/app-shell";

export const instant = false;

interface IAppLayoutProps {
  children: ReactNode;
}

/**
 * Authenticated app segment: session + domain profile gates, then shell.
 */
export default function AppLayout({
  children,
}: IAppLayoutProps): JSX.Element {
  return (
    <ApiProvider>
      <ProtectedRoute>
        <ProfileGate>
          <AppShell>{children}</AppShell>
        </ProfileGate>
      </ProtectedRoute>
    </ApiProvider>
  );
}
