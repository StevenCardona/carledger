import type { JSX, ReactNode } from "react";

import { AuthFormPanelView } from "@/features/auth/components/auth-form-panel.view";
import { AuthMarketingPanelView } from "@/features/auth/components/auth-marketing-panel.view";

interface IAuthScreenViewProps {
  children: ReactNode;
}

/**
 * Split auth layout: marketing panel (desktop left / mobile below) + Clerk form.
 * Desktop locks to the viewport (no scroll); mobile may scroll naturally.
 */
export function AuthScreenView({
  children,
}: IAuthScreenViewProps): JSX.Element {
  return (
    <div className="grid min-h-dvh bg-white lg:h-dvh lg:min-h-0 lg:overflow-hidden lg:grid-cols-2">
      <div className="order-2 border-t border-border lg:order-1 lg:h-full lg:overflow-hidden lg:border-t-0">
        <AuthMarketingPanelView />
      </div>
      <div className="order-1 bg-white lg:order-2 lg:h-full lg:overflow-hidden">
        <AuthFormPanelView>{children}</AuthFormPanelView>
      </div>
    </div>
  );
}
