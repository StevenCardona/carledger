import { shadcn } from "@clerk/ui/themes";
import type { ComponentProps } from "react";
import type { ClerkProvider } from "@clerk/nextjs";

type ClerkAppearance = NonNullable<
  ComponentProps<typeof ClerkProvider>["appearance"]
>;

/**
 * Clerk Appearance mapped to CarLedger design-system tokens via CSS variables
 * and the official shadcn theme from @clerk/ui.
 */
export const clerkAppearance: ClerkAppearance = {
  theme: shadcn,
  variables: {
    colorPrimary: "#2563EB",
    colorPrimaryForeground: "#FFFFFF",
    colorDanger: "#EF4444",
    colorSuccess: "#22C55E",
    colorWarning: "#F59E0B",
    colorNeutral: "#0F172A",
    colorForeground: "#0F172A",
    colorMutedForeground: "#475569",
    colorBackground: "#FFFFFF",
    colorInput: "#FFFFFF",
    colorInputForeground: "#0F172A",
    borderRadius: "0.75rem",
    fontFamily: "Inter, system-ui, -apple-system, Segoe UI, Roboto, sans-serif",
    fontFamilyButtons:
      "Inter, system-ui, -apple-system, Segoe UI, Roboto, sans-serif",
  },
  elements: {
    rootBox: "w-full",
    cardBox: "w-full shadow-none",
    card: "w-full border-0 shadow-none bg-transparent p-0",
    header: "text-center",
    headerTitle: "text-2xl font-bold text-foreground",
    headerSubtitle: "text-sm text-muted-foreground",
    socialButtonsBlockButton:
      "border border-border bg-white hover:bg-muted text-foreground",
    formButtonPrimary:
      "bg-primary text-primary-foreground hover:bg-primary/90 shadow-none",
    formFieldInput:
      "border-border rounded-[10px] focus:border-primary focus:ring-primary",
    identityPreviewEditButton: "text-primary",
    formFieldLabel: "text-foreground text-sm font-medium",
    dividerLine: "bg-border",
    dividerText: "text-muted-foreground text-xs uppercase tracking-wide",
  },
};
