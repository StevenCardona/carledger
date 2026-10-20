import type { JSX, ReactNode } from "react";

interface IOnboardingScreenViewProps {
  accountSlot: ReactNode;
  children: ReactNode;
}

/**
 * Minimal chrome for onboarding: brand + account (sign-out) + form area.
 */
export function OnboardingScreenView({
  accountSlot,
  children,
}: IOnboardingScreenViewProps): JSX.Element {
  return (
    <div className="flex min-h-dvh flex-col bg-surface-page">
      <header className="flex items-center justify-between border-b border-border bg-card px-4 py-3 sm:px-6">
        <p className="text-lg font-bold text-primary">CarLedger</p>
        <div className="flex items-center gap-2">{accountSlot}</div>
      </header>
      <main className="flex flex-1 items-start justify-center px-4 py-10 sm:px-6">
        {children}
      </main>
    </div>
  );
}
