import { apiAgent } from "@/lib/api/api-agent";

export interface IReferenceRuleItem {
  id: string;
  type: string;
  cityId: string | null;
  departmentId: string | null;
  vehicleClassId: string | null;
  serviceTypeId: string | null;
  params: unknown;
  validFrom: string;
  validTo: string | null;
  source: string | null;
}

export interface IGetReferenceRulesParams {
  type?: string;
  cityId?: string | null;
  vehicleClassId?: string | null;
  asOf?: string;
}

/**
 * GET /api/v1/reference/rules — approved regulatory rules (F1-06).
 */
export function getReferenceRules(
  params: IGetReferenceRulesParams = {},
): Promise<IReferenceRuleItem[]> {
  return apiAgent.get<IReferenceRuleItem[]>("/api/v1/reference/rules", {
    params: {
      type: params.type,
      cityId: params.cityId || undefined,
      vehicleClassId: params.vehicleClassId || undefined,
      asOf: params.asOf,
    },
  });
}
