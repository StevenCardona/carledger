'use client'

import { Wrench } from 'lucide-react'
import { cn } from '@/lib/utils'
import { maintenanceTypeIcons } from '../../constants/maintenanceTypeIcons'
import type { MaintenanceType } from '../../models/maintenance'

interface MaintenanceTypeTilesProps {
  /** Id of the element that names the group. */
  labelledBy: string
  types: MaintenanceType[]
  chosenTypeIds: string[]
  onChange: (typeIds: string[]) => void
}

/** "¿Qué se le hizo?": one tile with its icon per maintenance type; several can be chosen. */
export function MaintenanceTypeTiles({ labelledBy, types, chosenTypeIds, onChange }: MaintenanceTypeTilesProps) {
  const toggleType = (typeId: string) => {
    if (!chosenTypeIds.includes(typeId)) {
      onChange([...chosenTypeIds, typeId])
      return
    }
    const remainingTypeIds = chosenTypeIds.filter((chosenTypeId) => {
      return chosenTypeId !== typeId
    })
    onChange(remainingTypeIds)
  }

  return (
    <div
      role="group"
      aria-labelledby={labelledBy}
      aria-describedby="maintenance-types-error"
      className="grid grid-cols-2 gap-2 sm:grid-cols-4"
    >
      {types.map((type) => {
        const isChosen = chosenTypeIds.includes(type.id)
        const Icon = maintenanceTypeIcons[type.code] ?? Wrench
        return (
          <button
            key={type.id}
            type="button"
            aria-pressed={isChosen}
            onClick={() => {
              toggleType(type.id)
            }}
            className={cn(
              'flex min-h-18 flex-col items-center justify-center gap-1 rounded-xl border px-1.5 py-1.5 text-center text-caption leading-tight font-semibold transition-colors outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
              isChosen && 'border-primary bg-primary text-primary-foreground',
              !isChosen && 'bg-card hover:border-primary hover:text-primary',
            )}
          >
            <Icon className="size-5 shrink-0" aria-hidden="true" />
            {type.name}
          </button>
        )
      })}
    </div>
  )
}
