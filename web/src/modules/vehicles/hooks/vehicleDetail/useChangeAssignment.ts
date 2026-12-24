import { useMutation, useQueryClient } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { assignPerson, endAssignment } from '../../apis/assignmentApi'
import type { NewAssignment } from '../../models/assignment'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

type AssignmentChange = { kind: 'assign'; assignment: NewAssignment } | { kind: 'end'; assignmentId: string }

/** "+ Asignar" and "Quitar"; the vehicle, the list and the people all show who drives, so all reload. */
export function useChangeAssignment(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (change: AssignmentChange) => {
      if (change.kind === 'assign') {
        return assignPerson(vehicleId, change.assignment)
      }
      return endAssignment(change.assignmentId)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
    },
  })
}
