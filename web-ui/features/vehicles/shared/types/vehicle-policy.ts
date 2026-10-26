/** Insurance policy from GET/POST /vehicles/{id}/policies (B-05). */
export interface IVehiclePolicyApiItem {
  id: string;
  vehicleId: string;
  insurerProviderId: string | null;
  policyType: string;
  policyNumber: string | null;
  coverageNotes: string | null;
  premiumTotal: number;
  paymentMode: string;
  installmentsCount: number | null;
  installmentAmount: number | null;
  startsOn: string;
  endsOn: string;
  status: string;
  paidAmount: number;
  currency: string;
}

export interface ICreateVehiclePolicyBody {
  insurerProviderId?: string | null;
  insurerProviderName?: string | null;
  policyType: string;
  policyNumber?: string | null;
  coverageNotes?: string | null;
  premiumTotal: number;
  currency?: string;
  paymentMode?: string | null;
  installmentsCount?: number | null;
  installmentAmount?: number | null;
  startsOn: string;
  endsOn: string;
}

export const POLICY_TYPE_OPTIONS = [
  { id: "soat", label: "SOAT" },
  { id: "all_risk", label: "Todo riesgo" },
  { id: "civil_liability", label: "Responsabilidad civil" },
  { id: "life", label: "Vida" },
  { id: "other", label: "Otro" },
] as const;

export const POLICY_PAYMENT_OPTIONS = [
  { id: "single", label: "Pago único" },
  { id: "installments", label: "Cuotas" },
] as const;

/**
 * Spanish label for a policy type code.
 */
export function policyTypeLabel(code: string | null | undefined): string {
  if (!code) {
    return "";
  }
  return POLICY_TYPE_OPTIONS.find((o) => o.id === code)?.label ?? code;
}

/**
 * Spanish label for a policy status.
 */
export function policyStatusLabel(code: string | null | undefined): string {
  if (code === "active") {
    return "Vigente";
  }
  if (code === "expired") {
    return "Vencida";
  }
  if (code === "cancelled") {
    return "Cancelada";
  }
  return code ?? "";
}
