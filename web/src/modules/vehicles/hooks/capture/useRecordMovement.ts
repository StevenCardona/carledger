import { useMutation, useQueryClient } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { createExpense, createFuelLog, createIncome } from '../../apis/movementApi'
import type { NewExpense, NewFuelLog, NewIncome } from '../../models/movement'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

type MovementRequest =
  | { kind: 'fuel'; vehicleId: string; fuelLog: NewFuelLog }
  | { kind: 'expense'; vehicleId: string; expense: NewExpense }
  | { kind: 'income'; vehicleId: string; income: NewIncome }

/** "Guardar tanqueo / gasto / ingreso": the month card, history, km and lists load again without a reload. */
export function useRecordMovement() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: MovementRequest) => {
      if (request.kind === 'fuel') {
        return createFuelLog(request.vehicleId, request.fuelLog)
      }
      if (request.kind === 'expense') {
        return createExpense(request.vehicleId, request.expense)
      }
      return createIncome(request.vehicleId, request.income)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
    },
  })
}
