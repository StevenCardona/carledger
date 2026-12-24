'use client'

import { Banknote, Fuel, Plus, Receipt, Wrench } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { DropdownMenu, DropdownMenuContent, DropdownMenuItem, DropdownMenuTrigger } from '@/components/ui/dropdown-menu'
import type { MovementKind } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { MovementDialog } from './MovementDialog'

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
          <DropdownMenuItem
            onSelect={() => {
              setOpenKind('fuel')
            }}
          >
            <Fuel aria-hidden="true" />
            {t('kinds.fuel')}
          </DropdownMenuItem>
          <DropdownMenuItem
            onSelect={() => {
              setOpenKind('expense')
            }}
          >
            <Receipt aria-hidden="true" />
            {t('kinds.expense')}
          </DropdownMenuItem>
          <DropdownMenuItem
            onSelect={() => {
              setOpenKind('income')
            }}
          >
            <Banknote aria-hidden="true" />
            {t('kinds.income')}
          </DropdownMenuItem>
          <DropdownMenuItem
            onSelect={() => {
              setOpenKind('maintenance')
            }}
          >
            <Wrench aria-hidden="true" />
            {t('kinds.maintenance')}
          </DropdownMenuItem>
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
