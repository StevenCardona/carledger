"use client";

import { useState, type JSX } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { createVehiclePolicy } from "@/features/vehicles/shared/api/create-vehicle-policy";
import { getVehiclePolicies } from "@/features/vehicles/shared/api/get-vehicle-policies";
import { VEHICLE_POLICIES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  POLICY_PAYMENT_OPTIONS,
  POLICY_TYPE_OPTIONS,
  policyStatusLabel,
  policyTypeLabel,
} from "@/features/vehicles/shared/types/vehicle-policy";
import { FieldLabel } from "@/shared/components/field-label";
import { MoneyText } from "@/shared/components/money-text";
import { ProviderAutocomplete } from "@/shared/components/provider-autocomplete";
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
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { formatIsoDateEsCO } from "@/shared/lib/format-es-co";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IVehiclePoliciesSectionProps {
  vehicleId: string;
}

function defaultEndsOn(): string {
  const start = todayColombiaIsoDate();
  const [y, m, d] = start.split("-").map(Number);
  const date = new Date(Date.UTC(y!, m! - 1, d!));
  date.setUTCFullYear(date.getUTCFullYear() + 1);
  return date.toISOString().slice(0, 10);
}

/**
 * Ficha → Seguros y pólizas (B-05 / web-ui-18).
 */
export function VehiclePoliciesSection({
  vehicleId,
}: IVehiclePoliciesSectionProps): JSX.Element {
  const queryClient = useQueryClient();
  const [createOpen, setCreateOpen] = useState(false);
  const [policyType, setPolicyType] = useState<string>("soat");
  const [premiumTotal, setPremiumTotal] = useState("");
  const [startsOn, setStartsOn] = useState(todayColombiaIsoDate());
  const [endsOn, setEndsOn] = useState(defaultEndsOn());
  const [paymentMode, setPaymentMode] = useState("single");
  const [installmentsCount, setInstallmentsCount] = useState("12");
  const [insurerName, setInsurerName] = useState("");
  const [insurerId, setInsurerId] = useState<string | null>(null);
  const [policyNumber, setPolicyNumber] = useState("");
  const [formError, setFormError] = useState<string | null>(null);

  const policiesQuery = useQuery({
    queryKey: [...VEHICLE_POLICIES_QUERY_KEY, vehicleId],
    queryFn: () => getVehiclePolicies(vehicleId),
  });

  const createMutation = useMutation({
    mutationFn: () => {
      const premium = Number(premiumTotal.replace(",", "."));
      if (!Number.isFinite(premium) || premium < 0) {
        throw new Error("Indica el valor de la prima.");
      }
      if (!startsOn || !endsOn) {
        throw new Error("Indica las fechas de la póliza.");
      }
      const body = {
        policyType,
        premiumTotal: premium,
        currency: "COP",
        paymentMode,
        startsOn,
        endsOn,
        policyNumber: policyNumber.trim() || null,
        insurerProviderId: insurerId,
        insurerProviderName: insurerId ? null : insurerName.trim() || null,
        installmentsCount:
          paymentMode === "installments"
            ? Number(installmentsCount) || null
            : null,
      };
      return createVehiclePolicy(vehicleId, body);
    },
    onSuccess: () => {
      toast.success("Póliza registrada.");
      setCreateOpen(false);
      resetForm();
      void queryClient.invalidateQueries({
        queryKey: VEHICLE_POLICIES_QUERY_KEY,
      });
      void queryClient.invalidateQueries({
        queryKey: ["vehicles", "pending-items"],
      });
    },
    onError: (error) => {
      const message =
        error instanceof ApiRequestError || error instanceof Error
          ? error.message
          : "No se pudo registrar la póliza.";
      setFormError(message);
      toast.error(message);
    },
  });

  function resetForm(): void {
    setPolicyType("soat");
    setPremiumTotal("");
    setStartsOn(todayColombiaIsoDate());
    setEndsOn(defaultEndsOn());
    setPaymentMode("single");
    setInstallmentsCount("12");
    setInsurerName("");
    setInsurerId(null);
    setPolicyNumber("");
    setFormError(null);
  }

  const policies = policiesQuery.data ?? [];

  return (
    <section className="space-y-4 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-base font-semibold">Seguros y pólizas</h2>
        <Button
          type="button"
          size="sm"
          className="min-h-11"
          onClick={() => {
            resetForm();
            setCreateOpen(true);
          }}
        >
          Agregar póliza
        </Button>
      </div>

      {policiesQuery.isLoading ? (
        <div className="space-y-2">
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {policiesQuery.isError ? (
        <QueryErrorState
          variant="card"
          title="No pudimos cargar las pólizas"
          message={
            policiesQuery.error?.message ??
            "No se pudo cargar seguros y pólizas."
          }
          onRetry={() => {
            void policiesQuery.refetch();
          }}
        />
      ) : null}

      {policiesQuery.isSuccess && policies.length === 0 ? (
        <p className="text-sm text-muted-foreground">
          Aún no hay pólizas registradas. Agrega el SOAT o tu seguro para
          llevar el vencimiento y lo pagado.
        </p>
      ) : null}

      {policiesQuery.isSuccess && policies.length > 0 ? (
        <ul className="divide-y divide-border/60">
          {policies.map((policy) => (
            <li
              key={policy.id}
              className="flex flex-wrap items-start justify-between gap-2 py-3"
            >
              <div className="min-w-0 space-y-1">
                <p className="text-sm font-medium">
                  {policyTypeLabel(policy.policyType)}
                  {policy.policyNumber
                    ? ` · ${policy.policyNumber}`
                    : ""}
                </p>
                <p className="text-xs text-muted-foreground">
                  Vigencia {formatIsoDateEsCO(policy.startsOn)} –{" "}
                  {formatIsoDateEsCO(policy.endsOn)}
                </p>
                <p className="text-xs text-muted-foreground">
                  Pagado{" "}
                  <MoneyText
                    amount={policy.paidAmount}
                    currency={policy.currency}
                    className="inline text-xs"
                  />{" "}
                  de{" "}
                  <MoneyText
                    amount={policy.premiumTotal}
                    currency={policy.currency}
                    className="inline text-xs"
                  />
                </p>
              </div>
              <StatusBadge
                tone={
                  policy.status === "active"
                    ? "success"
                    : policy.status === "expired"
                      ? "warning"
                      : "muted"
                }
              >
                {policyStatusLabel(policy.status)}
              </StatusBadge>
            </li>
          ))}
        </ul>
      ) : null}

      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open);
          if (!open) {
            resetForm();
          }
        }}
      >
        <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Agregar póliza</DialogTitle>
            <DialogDescription>
              Registra SOAT, todo riesgo u otra póliza. Crearemos el pendiente
              de renovación con la fecha de vencimiento.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 py-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="policy-type" required>
                Tipo
              </FieldLabel>
              <select
                id="policy-type"
                className={formFieldClassName}
                value={policyType}
                onChange={(event) => setPolicyType(event.target.value)}
                disabled={createMutation.isPending}
              >
                {POLICY_TYPE_OPTIONS.map((option) => (
                  <option key={option.id} value={option.id}>
                    {option.label}
                  </option>
                ))}
              </select>
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="policy-premium" required>
                Prima total
              </FieldLabel>
              <input
                id="policy-premium"
                type="number"
                inputMode="decimal"
                min={0}
                step="1"
                placeholder="450000"
                className={formFieldClassName}
                value={premiumTotal}
                onChange={(event) => setPremiumTotal(event.target.value)}
                disabled={createMutation.isPending}
              />
            </div>

            <div className="grid gap-3 sm:grid-cols-2">
              <div className="space-y-1.5">
                <FieldLabel htmlFor="policy-starts" required>
                  Inicio
                </FieldLabel>
                <input
                  id="policy-starts"
                  type="date"
                  className={formFieldClassName}
                  value={startsOn}
                  onChange={(event) => setStartsOn(event.target.value)}
                  disabled={createMutation.isPending}
                />
              </div>
              <div className="space-y-1.5">
                <FieldLabel htmlFor="policy-ends" required>
                  Vence
                </FieldLabel>
                <input
                  id="policy-ends"
                  type="date"
                  className={formFieldClassName}
                  value={endsOn}
                  onChange={(event) => setEndsOn(event.target.value)}
                  disabled={createMutation.isPending}
                />
              </div>
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="policy-payment">Forma de pago</FieldLabel>
              <select
                id="policy-payment"
                className={formFieldClassName}
                value={paymentMode}
                onChange={(event) => setPaymentMode(event.target.value)}
                disabled={createMutation.isPending}
              >
                {POLICY_PAYMENT_OPTIONS.map((option) => (
                  <option key={option.id} value={option.id}>
                    {option.label}
                  </option>
                ))}
              </select>
            </div>

            {paymentMode === "installments" ? (
              <div className="space-y-1.5">
                <FieldLabel htmlFor="policy-installments" required>
                  Número de cuotas
                </FieldLabel>
                <input
                  id="policy-installments"
                  type="number"
                  inputMode="numeric"
                  min={2}
                  className={formFieldClassName}
                  value={installmentsCount}
                  onChange={(event) => setInstallmentsCount(event.target.value)}
                  disabled={createMutation.isPending}
                />
              </div>
            ) : null}

            <div className="space-y-1.5">
              <FieldLabel htmlFor="policy-insurer">Aseguradora</FieldLabel>
              <ProviderAutocomplete
                id="policy-insurer"
                type="insurer"
                value={insurerName}
                onChange={(name, id) => {
                  setInsurerName(name);
                  setInsurerId(id);
                }}
                placeholder="Sura, Bolívar…"
                disabled={createMutation.isPending}
              />
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="policy-number">Número de póliza</FieldLabel>
              <input
                id="policy-number"
                type="text"
                maxLength={80}
                className={formFieldClassName}
                value={policyNumber}
                onChange={(event) => setPolicyNumber(event.target.value)}
                disabled={createMutation.isPending}
              />
            </div>

            {formError ? (
              <p className="text-sm text-destructive" role="alert">
                {formError}
              </p>
            ) : null}
          </div>

          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              disabled={createMutation.isPending}
              onClick={() => setCreateOpen(false)}
            >
              Cancelar
            </Button>
            <Button
              type="button"
              disabled={createMutation.isPending}
              onClick={() => {
                setFormError(null);
                createMutation.mutate();
              }}
            >
              {createMutation.isPending ? "Guardando…" : "Guardar póliza"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </section>
  );
}
