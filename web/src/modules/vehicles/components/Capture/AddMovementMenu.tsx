'use client'

import { Plus } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuTrigger } from '@/components/ui/dropdown-menu'
import type { MovementKind } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { MovementDialog } from './MovementDialog'
import { movementKinds } from '../../constants/movementKinds'

interface AddMovementMenuProps {
  vehicle: VehicleDetail
}

/** "Agregar" on the vehicle page: tanqueo, gasto or ingreso for this vehicle. */
export function AddMovementMenu({ vehicle }: AddMovementMenuProps) {
  const t = useTranslations('capture')
  const [openKind, setOpenKind] = useState<MovementKind | null>(null)

  return (
    <>
      <DropdownMenu>
        <DropdownMenuTrigger asChild>
          <Button type="button">
            <Plus aria-hidden="true" />
            {t('add')}
          </Button>
        </DropdownMenuTrigger>
        <DropdownMenuContent align="end" className="min-w-48">
          {movementKinds.map(({ kind, icon: Icon }) => {
            return (
              <DropdownMenuItem
                key={kind}
                onSelect={() => {
                  setOpenKind(kind)
                }}
              >
                <Icon aria-hidden="true" />
                {t(`kinds.${kind}`)}
              </DropdownMenuItem>
            )
          })}
        </DropdownMenuContent>
      </DropdownMenu>
      {openKind !== null && (
        <MovementDialog
          kind={openKind}
          vehicle={vehicle}
          onClose={() => {
            setOpenKind(null)
          }}
        />
      )}
    </>
  )
}
