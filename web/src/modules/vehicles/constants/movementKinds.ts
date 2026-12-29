import { Banknote, Fuel, Receipt, Wrench, type LucideIcon } from 'lucide-react'
import type { MovementKind } from '../models/movement'

/** What can be recorded, in the order it is offered. */
export const movementKinds: { kind: MovementKind; icon: LucideIcon }[] = [
  { kind: 'fuel', icon: Fuel },
  { kind: 'expense', icon: Receipt },
  { kind: 'income', icon: Banknote },
  { kind: 'maintenance', icon: Wrench },
]
