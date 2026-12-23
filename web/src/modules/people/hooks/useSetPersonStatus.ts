import { useMutation, useQueryClient } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { activatePerson, inactivatePerson } from '../apis/personApi'

/** "Inhabilitar" / "Habilitar"; inactivating ends the person's current assignments, so vehicles reload too. */
export function useSetPersonStatus(personId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (isActive: boolean) => {
      return isActive ? activatePerson(personId) : inactivatePerson(personId)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
      await queryClient.invalidateQueries({ queryKey: ['vehicles'] })
    },
  })
}
