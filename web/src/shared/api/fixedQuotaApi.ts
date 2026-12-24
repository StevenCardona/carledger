import { httpClient } from '@/shared/api/httpClient'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { NewQuotaEntry, QuotaPeriods } from '@/shared/models/quotaPeriods'

export async function getQuotaPeriods(quotaId: string, from: string, signal?: AbortSignal): Promise<QuotaPeriods> {
  const periods = await httpClient.get<QuotaPeriods>(`/fixed-quotas/${quotaId}/periods`, { params: { from }, signal })
  return periods
}

/** "No se pagó", "Pagó una parte", "No aplica", "Abono" or "Perdonar". */
export async function recordQuotaEntry(quotaId: string, entry: NewQuotaEntry): Promise<FixedQuota> {
  const quota = await httpClient.post<FixedQuota>(`/fixed-quotas/${quotaId}/entries`, entry)
  return quota
}

/** The new amount applies from today; earlier quotas keep theirs. */
export async function changeQuotaAmount(quotaId: string, amount: number): Promise<FixedQuota> {
  const quota = await httpClient.post<FixedQuota>(`/fixed-quotas/${quotaId}/amount`, { amount })
  return quota
}

export async function pauseQuota(quotaId: string): Promise<FixedQuota> {
  const quota = await httpClient.post<FixedQuota>(`/fixed-quotas/${quotaId}/pause`, {})
  return quota
}

export async function resumeQuota(quotaId: string): Promise<FixedQuota> {
  const quota = await httpClient.post<FixedQuota>(`/fixed-quotas/${quotaId}/resume`, {})
  return quota
}

/** Ends it today; what is owed stays. */
export async function endQuota(quotaId: string): Promise<FixedQuota> {
  const quota = await httpClient.post<FixedQuota>(`/fixed-quotas/${quotaId}/end`, {})
  return quota
}
