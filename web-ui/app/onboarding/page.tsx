import type { Metadata } from "next";
import type { JSX } from "react";

import { OnboardingScreen } from "@/features/onboarding/onboarding-screen";

export const instant = false;

export const metadata: Metadata = {
  title: "Completar perfil",
  description: "Completa tus datos personales para usar CarLedger.",
};

/**
 * Post-login profile gate. Blocks the rest of the app until city + consent.
 */
export default function OnboardingPage(): JSX.Element {
  return <OnboardingScreen />;
}
