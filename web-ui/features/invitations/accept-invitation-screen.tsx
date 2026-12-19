"use client";

import { useEffect, useRef, useState, type JSX } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";

import { acceptMemberInvitation } from "@/features/vehicles/shared/api/accept-member-invitation";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IAcceptInvitationScreenProps {
  token: string;
}

/**
 * Accepts a vehicle member invitation token (B-01).
 */
export function AcceptInvitationScreen({
  token,
}: IAcceptInvitationScreenProps): JSX.Element {
  const router = useRouter();
  const [attempt, setAttempt] = useState(0);
  const [status, setStatus] = useState<"loading" | "success" | "error">(
    "loading",
  );
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [vehicleId, setVehicleId] = useState<string | null>(null);
  const inFlight = useRef(false);

  useEffect(() => {
    if (!token || inFlight.current) {
      return;
    }
    inFlight.current = true;
    setStatus("loading");
    setErrorMessage(null);

    void (async () => {
      try {
        const member = await acceptMemberInvitation(token);
        setVehicleId(member.vehicleId);
        setStatus("success");
        router.replace(`${APP_ROUTES.vehicles}/${member.vehicleId}`);
      } catch (error) {
        setStatus("error");
        setErrorMessage(
          error instanceof ApiRequestError
            ? error.message
            : "No se pudo aceptar la invitación.",
        );
      } finally {
        inFlight.current = false;
      }
    })();
  }, [attempt, router, token]);

  if (status === "loading") {
    return (
      <div className="mx-auto max-w-md space-y-4 py-12">
        <Skeleton className="h-8 w-48" />
        <Skeleton className="h-4 w-full" />
        <p className="text-sm text-muted-foreground">
          Aceptando invitación…
        </p>
      </div>
    );
  }

  if (status === "error") {
    return (
      <div className="mx-auto max-w-md space-y-4 py-12">
        <h1 className="text-xl font-semibold">Invitación</h1>
        <QueryErrorState
          variant="card"
          title="No pudimos aceptar la invitación"
          message={errorMessage ?? "No se pudo aceptar la invitación."}
          onRetry={() => {
            setAttempt((value) => value + 1);
          }}
        />
        <Button asChild variant="outline" className="min-h-11">
          <Link href={APP_ROUTES.vehicles}>Ir a mis vehículos</Link>
        </Button>
      </div>
    );
  }

  return (
    <div className="mx-auto max-w-md space-y-4 py-12">
      <h1 className="text-xl font-semibold">Invitación aceptada</h1>
      <p className="text-sm text-muted-foreground">
        Redirigiendo al vehículo…
      </p>
      {vehicleId ? (
        <Button asChild className="min-h-11">
          <Link href={`${APP_ROUTES.vehicles}/${vehicleId}`}>
            Abrir vehículo
          </Link>
        </Button>
      ) : null}
    </div>
  );
}
