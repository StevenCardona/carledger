import { useMutation, useQueryClient } from '@tanstack/react-query'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { dismissTip } from '../apis/tipApi'
import type { Tip } from '../models/tip'

/** Closes the tip at once; the next one (if any) comes with the refresh. */
export function useDismissTip() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (key: string) => {
      return dismissTip(key)
    },
    onMutate: (key) => {
      queryClient.setQueryData<Tip | null>(dashboardQueryKeys.tip, (currentTip) => {
        if (currentTip?.key === key) {
          return null
        }
        return currentTip
      })
    },
  })
}
