'use client'

import type { MovementKind } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { ExpenseDialog } from './ExpenseDialog'
import { FuelLogDialog } from './FuelLogDialog'
import { IncomeDialog } from './IncomeDialog'

interface MovementDialogProps {
  kind: MovementKind
  vehicle: VehicleDetail
  onClose: () => void
}

/** The capture dialog of one kind: tanqueo, gasto or ingreso. */
export function MovementDialog({ kind, vehicle, onClose }: MovementDialogProps) {
  if (kind === 'fuel') {
    return <FuelLogDialog vehicle={vehicle} onClose={onClose} />
  }
  if (kind === 'expense') {
    return <ExpenseDialog vehicle={vehicle} onClose={onClose} />
  }
  return <IncomeDialog vehicle={vehicle} onClose={onClose} />
}
