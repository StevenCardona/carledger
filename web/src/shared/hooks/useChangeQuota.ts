import { useMutation, useQueryClient } from '@tanstack/react-query'
import { changeQuotaAmount, endQuota, pauseQuota, recordQuotaEntry, resumeQuota } from '@/shared/api/fixedQuotaApi'
import type { NewQuotaEntry } from '@/shared/models/quotaPeriods'
import { peopleQueryKeys } from './peopleQueryKeys'
import { quotaQueryKeys } from './quotaQueryKeys'

export type QuotaChange =
  | { kind: 'entry'; entry: NewQuotaEntry }
  | { kind: 'amount'; amount: number }
  | { kind: 'pause' }
  | { kind: 'resume' }
  | { kind: 'end' }

/** Every change to a quota; balances show on the vehicle, its history, the person and the people list, so all reload. */
export function useChangeQuota(quotaId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (change: QuotaChange) => {
      if (change.kind === 'entry') {
        return recordQuotaEntry(quotaId, change.entry)
      }
      if (change.kind === 'amount') {
        return changeQuotaAmount(quotaId, change.amount)
      }
      if (change.kind === 'pause') {
        return pauseQuota(quotaId)
      }
      if (change.kind === 'resume') {
        return resumeQuota(quotaId)
      }
      return endQuota(quotaId)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: quotaQueryKeys.all })
      await queryClient.invalidateQueries({ queryKey: ['vehicles'] })
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
    },
  })
}
