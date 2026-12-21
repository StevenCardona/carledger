'use client'

import { Bike, Bus, CarFront, Truck, type LucideIcon } from 'lucide-react'
import { cn } from '@/lib/utils'

export interface VehicleTypeTileOption {
  code: string
  name: string
  /** Catalog group: Moto, Liviano, Pasajeros or Carga. */
  group: string
}

interface VehicleTypeTilesProps {
  labelledBy: string
  value: string | null
  options: VehicleTypeTileOption[]
  /** One option read from the card: shown selected, not changeable. */
  isLocked: boolean
  onChange: (code: string) => void
}

const groupIcons: Record<string, LucideIcon> = {
  Moto: Bike,
  Liviano: CarFront,
  Pasajeros: Bus,
  Carga: Truck,
}

/** "Tipo de vehículo" as tiles with an icon (wireframe 05b); the card decides which types are possible. */
export function VehicleTypeTiles({ labelledBy, value, options, isLocked, onChange }: VehicleTypeTilesProps) {
  return (
    <div role="radiogroup" aria-labelledby={labelledBy} className="grid grid-cols-2 gap-2 sm:grid-cols-4">
      {options.map((option) => {
        const isSelected = option.code === value
        const Icon = groupIcons[option.group] ?? CarFront
        return (
          <button
            key={option.code}
            type="button"
            role="radio"
            aria-checked={isSelected}
            disabled={isLocked}
            onClick={() => {
              onChange(option.code)
            }}
            className={cn(
              'flex min-h-11 flex-col items-center gap-1.5 rounded-xl border p-4 text-caption font-semibold transition-colors outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
              isSelected && 'border-primary bg-primary-soft text-primary',
              !isSelected && 'bg-card text-muted-foreground enabled:hover:border-primary enabled:hover:text-primary',
              isLocked && 'cursor-default',
            )}
          >
            <Icon className="size-6" aria-hidden="true" />
            {option.name}
          </button>
        )
      })}
    </div>
  )
}
