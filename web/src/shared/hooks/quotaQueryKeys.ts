/** React Query keys of fixed quotas; shared because the vehicle and the person pages both show them. */
export const quotaQueryKeys = {
  all: ['quotas'] as const,
  periods: (quotaId: string, from: string) => {
    return ['quotas', quotaId, 'periods', from] as const
  },
}
