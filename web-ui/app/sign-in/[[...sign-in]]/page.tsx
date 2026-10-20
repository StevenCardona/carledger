import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";
import { SignIn } from "@clerk/nextjs";

import { AuthScreen } from "@/features/auth/auth-screen";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Iniciar sesión",
  description: "Accede a CarLedger con tu cuenta.",
};

export default function SignInPage(): JSX.Element {
  return (
    <AuthScreen>
      <Suspense fallback={<Skeleton className="h-80 w-full rounded-xl" />}>
        <SignIn
          routing="path"
          path="/sign-in"
          signUpUrl="/sign-up"
          fallbackRedirectUrl="/vehicles"
          forceRedirectUrl="/vehicles"
        />
      </Suspense>
    </AuthScreen>
  );
}
