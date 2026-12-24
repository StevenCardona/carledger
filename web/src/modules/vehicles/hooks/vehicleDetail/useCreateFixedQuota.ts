import { useMutation, useQueryClient } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { quotaQueryKeys } from '@/shared/hooks/quotaQueryKeys'
import { createFixedQuota } from '../../apis/vehicleQuotaApi'
import type { NewFixedQuota } from '../../models/newFixedQuota'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

export function useCreateFixedQuota(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (newQuota: NewFixedQuota) => {
      return createFixedQuota(vehicleId, newQuota)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
      await queryClient.invalidateQueries({ queryKey: quotaQueryKeys.all })
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
    },
  })
}
