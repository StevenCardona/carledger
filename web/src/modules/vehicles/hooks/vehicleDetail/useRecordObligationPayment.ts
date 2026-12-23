import { useMutation, useQueryClient } from '@tanstack/react-query'
import { recordObligationPayment } from '../../apis/legalApi'
import type { ObligationPayment } from '../../models/obligation'
import type { ObligationType } from '../../models/vehicleSummary'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

interface PaymentRequest {
  type: ObligationType
  payment: ObligationPayment
}

/** "Guardar pago": status, monthly cost, history and pending items are loaded again without a reload. */
export function useRecordObligationPayment(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: PaymentRequest) => {
      return recordObligationPayment(vehicleId, request.type, request.payment)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}
