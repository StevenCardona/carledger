"use client";

import { useState, type JSX } from "react";
import { toast } from "sonner";

import { useCurrentUser } from "@/features/onboarding/hooks/use-current-user";
import { useUpdateCurrentUser } from "@/features/onboarding/hooks/use-update-current-user";
import { Switch } from "@/shared/components/ui/switch";

/**
 * F1-07 sidebar footer: toggle C2 anonymous aggregates consent.
 */
export function SidebarAggregateConsent(): JSX.Element | null {
  const profileQuery = useCurrentUser();
  const mutation = useUpdateCurrentUser();
  const [pending, setPending] = useState(false);

  const profile = profileQuery.data;
  if (!profile?.profileComplete || !profile.cityId) {
    return null;
  }

  const granted = Boolean(profile.consentAggregateAt);
  const busy = pending || mutation.isPending;

  async function onToggle(next: boolean): Promise<void> {
    if (!profile?.cityId || busy) {
      return;
    }
    setPending(true);
    try {
      await mutation.mutateAsync({
        cityId: profile.cityId,
        phone: profile.phone ?? undefined,
        dataConsentGranted: true,
        consentAggregateGranted: next,
      });
    } catch {
      toast.error("No se pudo actualizar el consentimiento. Intenta de nuevo.");
    } finally {
      setPending(false);
    }
  }

  return (
    <div className="mb-3 flex items-center justify-between gap-3 rounded-lg px-3 py-2">
      <label
        htmlFor="sidebar-aggregate-consent"
        className="min-w-0 flex-1 text-xs leading-snug text-sidebar-foreground/80"
      >
        Datos anónimos:{" "}
        <span className="font-medium text-sidebar-foreground">
          {granted ? "activado" : "desactivado"}
        </span>
      </label>
      <Switch
        id="sidebar-aggregate-consent"
        checked={granted}
        disabled={busy}
        onCheckedChange={(checked) => {
          void onToggle(checked);
        }}
        className="data-[state=checked]:bg-sidebar-primary"
      />
    </div>
  );
}
