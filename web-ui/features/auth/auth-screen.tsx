import type { JSX, ReactNode } from "react";

import { AuthScreenView } from "@/features/auth/auth-screen.view";

interface IAuthScreenProps {
  children: ReactNode;
}

/**
 * Auth feature entry: composes the split marketing + Clerk form layout.
 */
export function AuthScreen({ children }: IAuthScreenProps): JSX.Element {
  return <AuthScreenView>{children}</AuthScreenView>;
}
