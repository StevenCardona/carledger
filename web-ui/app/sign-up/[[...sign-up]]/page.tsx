import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";
import { SignUp } from "@clerk/nextjs";

import { AuthScreen } from "@/features/auth/auth-screen";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Crear cuenta",
  description: "Regístrate en CarLedger para administrar tus vehículos.",
};

export default function SignUpPage(): JSX.Element {
  return (
    <AuthScreen>
      <Suspense fallback={<Skeleton className="h-80 w-full rounded-xl" />}>
        <SignUp
          routing="path"
          path="/sign-up"
          signInUrl="/sign-in"
          fallbackRedirectUrl="/vehicles"
          forceRedirectUrl="/vehicles"
        />
      </Suspense>
    </AuthScreen>
  );
}
