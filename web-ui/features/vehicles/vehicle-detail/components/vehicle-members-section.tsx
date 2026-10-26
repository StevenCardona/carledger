"use client";

import { useMemo, useState, type JSX } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { createMemberInvitation } from "@/features/vehicles/shared/api/create-member-invitation";
import { getVehicleMembers } from "@/features/vehicles/shared/api/get-vehicle-members";
import { revokeVehicleMember } from "@/features/vehicles/shared/api/revoke-vehicle-member";
import {
  memberRoleLabel,
  type ICreateMemberInvitationResult,
} from "@/features/vehicles/shared/types/vehicle-member";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { StatusBadge } from "@/shared/components/status-badge";
import { Button } from "@/shared/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { ApiRequestError } from "@/lib/api/api-agent";

const INVITE_ROLES = [
  { id: "admin", label: "Administrador" },
  { id: "collaborator", label: "Colaborador" },
  { id: "viewer", label: "Lector" },
] as const;

interface IVehicleMembersSectionProps {
  vehicleId: string;
}

function absoluteInviteUrl(inviteUrl: string): string {
  if (inviteUrl.startsWith("http")) {
    return inviteUrl;
  }
  if (typeof window === "undefined") {
    return inviteUrl;
  }
  return `${window.location.origin}${inviteUrl.startsWith("/") ? "" : "/"}${inviteUrl}`;
}

/**
 * Ficha → Personas con acceso (B-01 / web-ui-14).
 */
export function VehicleMembersSection({
  vehicleId,
}: IVehicleMembersSectionProps): JSX.Element {
  const queryClient = useQueryClient();
  const [inviteOpen, setInviteOpen] = useState(false);
  const [inviteRole, setInviteRole] =
    useState<(typeof INVITE_ROLES)[number]["id"]>("collaborator");
  const [inviteResult, setInviteResult] =
    useState<ICreateMemberInvitationResult | null>(null);

  const membersQuery = useQuery({
    queryKey: ["vehicle-members", vehicleId],
    queryFn: () => getVehicleMembers(vehicleId),
  });

  const inviteMutation = useMutation({
    mutationFn: () =>
      createMemberInvitation(vehicleId, { role: inviteRole }),
    onSuccess: (data) => {
      setInviteResult(data);
      void queryClient.invalidateQueries({
        queryKey: ["vehicle-members", vehicleId],
      });
    },
    onError: (error) => {
      const message =
        error instanceof ApiRequestError
          ? error.message
          : "No se pudo crear la invitación.";
      toast.error(message);
    },
  });

  const revokeMutation = useMutation({
    mutationFn: (memberId: string) =>
      revokeVehicleMember(vehicleId, memberId),
    onSuccess: () => {
      toast.success("Acceso quitado.");
      void queryClient.invalidateQueries({
        queryKey: ["vehicle-members", vehicleId],
      });
    },
    onError: (error) => {
      const message =
        error instanceof ApiRequestError
          ? error.message
          : "No se pudo quitar el acceso.";
      toast.error(message);
    },
  });

  const canInvite = useMemo(() => {
    const members = membersQuery.data ?? [];
    const me = members.find(
      (member) =>
        member.status === "active" &&
        (member.role === "owner" || member.role === "admin"),
    );
    return Boolean(me) || members.some((m) => m.role === "owner");
  }, [membersQuery.data]);

  const members = membersQuery.data ?? [];

  async function copyLink(): Promise<void> {
    if (!inviteResult) {
      return;
    }
    const url = absoluteInviteUrl(inviteResult.inviteUrl);
    try {
      await navigator.clipboard.writeText(url);
      toast.success("Enlace copiado.");
    } catch {
      toast.error("No se pudo copiar el enlace.");
    }
  }

  function shareWhatsApp(): void {
    if (!inviteResult) {
      return;
    }
    const url = absoluteInviteUrl(inviteResult.inviteUrl);
    const text = encodeURIComponent(
      `Te invito a gestionar un vehículo en CarLedger: ${url}`,
    );
    window.open(`https://wa.me/?text=${text}`, "_blank", "noopener,noreferrer");
  }

  return (
    <section className="space-y-4 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-base font-semibold">Personas con acceso</h2>
        <Button
          type="button"
          size="sm"
          className="min-h-11"
          disabled={!canInvite && membersQuery.isSuccess}
          onClick={() => {
            setInviteResult(null);
            setInviteRole("collaborator");
            setInviteOpen(true);
          }}
        >
          Invitar
        </Button>
      </div>

      {membersQuery.isLoading ? (
        <div className="space-y-2">
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {membersQuery.isError ? (
        <QueryErrorState
          variant="card"
          title="No pudimos cargar el acceso"
          message={
            membersQuery.error?.message ??
            "No se pudo cargar las personas con acceso."
          }
          onRetry={() => {
            void membersQuery.refetch();
          }}
        />
      ) : null}

      {membersQuery.isSuccess && members.length === 0 ? (
        <p className="text-sm text-muted-foreground">
          Solo tú tienes acceso a este vehículo.
        </p>
      ) : null}

      {membersQuery.isSuccess && members.length > 0 ? (
        <ul className="divide-y divide-border/60">
          {members.map((member) => {
            const name =
              member.displayName?.trim() ||
              member.email?.trim() ||
              (member.status === "pending" ? "Invitación pendiente" : "Sin nombre");
            const canRevoke =
              member.role !== "owner" && member.status !== "revoked";
            return (
              <li
                key={member.id}
                className="flex flex-wrap items-center justify-between gap-2 py-3"
              >
                <div className="min-w-0">
                  <p className="truncate text-sm font-medium">{name}</p>
                  <p className="text-xs text-muted-foreground">
                    {memberRoleLabel(member.role)}
                    {member.status === "pending" ? " · Pendiente" : ""}
                  </p>
                </div>
                <div className="flex items-center gap-2">
                  <StatusBadge
                    tone={
                      member.status === "pending"
                        ? "warning"
                        : member.role === "owner"
                          ? "info"
                          : "muted"
                    }
                  >
                    {memberRoleLabel(member.role)}
                  </StatusBadge>
                  {canRevoke ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      className="min-h-11 text-destructive"
                      disabled={revokeMutation.isPending}
                      onClick={() => {
                        revokeMutation.mutate(member.id);
                      }}
                    >
                      Quitar acceso
                    </Button>
                  ) : null}
                </div>
              </li>
            );
          })}
        </ul>
      ) : null}

      <Dialog
        open={inviteOpen}
        onOpenChange={(open) => {
          setInviteOpen(open);
          if (!open) {
            setInviteResult(null);
          }
        }}
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Invitar persona</DialogTitle>
            <DialogDescription>
              Genera un enlace de un solo uso (7 días) para compartir por
              WhatsApp o copiar.
            </DialogDescription>
          </DialogHeader>

          {!inviteResult ? (
            <div className="space-y-3 py-2">
              <p className="text-sm font-medium">Rol</p>
              <div className="space-y-2">
                {INVITE_ROLES.map((role) => (
                  <label
                    key={role.id}
                    className="flex min-h-11 cursor-pointer items-center gap-2 rounded-lg px-2 hover:bg-muted"
                  >
                    <input
                      type="radio"
                      name="invite-role"
                      checked={inviteRole === role.id}
                      onChange={() => setInviteRole(role.id)}
                    />
                    <span className="text-sm">{role.label}</span>
                  </label>
                ))}
              </div>
            </div>
          ) : (
            <div className="space-y-2 py-2">
              <p className="text-sm text-muted-foreground break-all">
                {absoluteInviteUrl(inviteResult.inviteUrl)}
              </p>
            </div>
          )}

          <DialogFooter className="flex-col gap-2 sm:flex-col">
            {!inviteResult ? (
              <Button
                type="button"
                className="min-h-11 w-full"
                disabled={inviteMutation.isPending}
                onClick={() => inviteMutation.mutate()}
              >
                {inviteMutation.isPending
                  ? "Generando…"
                  : "Generar enlace"}
              </Button>
            ) : (
              <>
                <Button
                  type="button"
                  className="min-h-11 w-full"
                  onClick={() => {
                    void copyLink();
                  }}
                >
                  Copiar enlace
                </Button>
                <Button
                  type="button"
                  variant="outline"
                  className="min-h-11 w-full"
                  onClick={shareWhatsApp}
                >
                  Compartir por WhatsApp
                </Button>
              </>
            )}
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </section>
  );
}
