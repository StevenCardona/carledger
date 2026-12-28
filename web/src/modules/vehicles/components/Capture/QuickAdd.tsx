'use client'

import { Banknote, CarFront, Fuel, Plus, Receipt, Wrench } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Label } from '@/components/ui/label'
import { cn } from '@/lib/utils'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingDialog } from '@/shared/components/LoadingDialog'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { useVehicle } from '../../hooks/vehicleDetail/useVehicle'
import { useVehicles } from '../../hooks/useVehicles'
import type { MovementKind } from '../../models/movement'
import { MovementDialog } from './MovementDialog'

interface QuickAddProps {
  /** `fab`: the round "+" in the phone bottom bar; `sidebar`: "Registrar algo" in the desktop menu; `hero`: on Inicio. */
  variant: 'fab' | 'sidebar' | 'hero'
}

const kinds: { kind: MovementKind; icon: typeof Fuel }[] = [
  { kind: 'fuel', icon: Fuel },
  { kind: 'expense', icon: Receipt },
  { kind: 'income', icon: Banknote },
  { kind: 'maintenance', icon: Wrench },
]

/** White on the blue banner and on the dark menu, so it is not mistaken for the active page. */
const whiteButtonClassName = 'bg-card text-primary shadow-md hover:bg-primary-soft hover:text-primary-hover'

/** The global "+" (wireframe 03): pick what and for which vehicle, then the capture dialog. */
export function QuickAdd({ variant }: QuickAddProps) {
  const t = useTranslations('capture')
  const [isPickerOpen, setIsPickerOpen] = useState(false)
  const [chosen, setChosen] = useState<{ kind: MovementKind; vehicleId: string } | null>(null)

  return (
    <>
      {variant === 'fab' && (
        <button
          type="button"
          aria-label={t('quickAdd')}
          onClick={() => {
            setIsPickerOpen(true)
          }}
          className="-mt-6 flex size-13 shrink-0 items-center justify-center rounded-full bg-primary text-primary-foreground shadow-card outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
        >
          <Plus className="size-6" aria-hidden="true" />
        </button>
      )}
      {variant === 'sidebar' && (
        <Button
          type="button"
          className={cn('mb-4 w-full', whiteButtonClassName)}
          onClick={() => {
            setIsPickerOpen(true)
          }}
        >
          <Plus aria-hidden="true" />
          {t('quickAdd')}
        </Button>
      )}
      {variant === 'hero' && (
        <Button
          type="button"
          className={whiteButtonClassName}
          onClick={() => {
            setIsPickerOpen(true)
          }}
        >
          <Plus aria-hidden="true" />
          {t('quickAdd')}
        </Button>
      )}
      {isPickerOpen && (
        <QuickAddPicker
          onClose={() => {
            setIsPickerOpen(false)
          }}
          onChoose={(kind, vehicleId) => {
            setIsPickerOpen(false)
            setChosen({ kind, vehicleId })
          }}
        />
      )}
      {chosen !== null && (
        <ChosenMovementDialog
          kind={chosen.kind}
          vehicleId={chosen.vehicleId}
          onClose={() => {
            setChosen(null)
          }}
        />
      )}
    </>
  )
}

interface QuickAddPickerProps {
  onClose: () => void
  onChoose: (kind: MovementKind, vehicleId: string) => void
}

/** "¿Qué quieres registrar?": the vehicle (when there is more than one) and one big button per kind. */
function QuickAddPicker({ onClose, onChoose }: QuickAddPickerProps) {
  const t = useTranslations('capture')
  const vehiclesQuery = useVehicles(null)
  const vehicles = (vehiclesQuery.data?.pages ?? []).flatMap((page) => {
    return page.items
  })
  const [pickedVehicleId, setPickedVehicleId] = useState('')
  const vehicleId = pickedVehicleId === '' ? (vehicles[0]?.id ?? '') : pickedVehicleId

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent aria-describedby={undefined} className="sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>{t('pickTitle')}</DialogTitle>
        </DialogHeader>
        {vehiclesQuery.isPending && <Skeleton className="h-32" />}
        {vehiclesQuery.isError && (
          <ErrorState
            onRetry={() => {
              void vehiclesQuery.refetch()
            }}
          />
        )}
        {vehiclesQuery.isSuccess && vehicles.length === 0 && (
          <div className="flex flex-col items-start gap-3">
            <p className="text-muted-foreground">{t('noVehicles')}</p>
            <Button asChild>
              <Link href="/vehicles/new" onClick={onClose}>
                <CarFront aria-hidden="true" />
                {t('addVehicle')}
              </Link>
            </Button>
          </div>
        )}
        {vehicles.length > 0 && (
          <div className="flex flex-col gap-4">
            {vehicles.length > 1 && (
              <div className="flex flex-col gap-1.5">
                <Label htmlFor="quick-add-vehicle">{t('vehicle')}</Label>
                <NativeSelect
                  id="quick-add-vehicle"
                  value={vehicleId}
                  onChange={(event) => {
                    setPickedVehicleId(event.target.value)
                  }}
                >
                  {vehicles.map((vehicle) => {
                    return (
                      <option key={vehicle.id} value={vehicle.id}>
                        {vehicle.makeName} {vehicle.lineName} · {vehicle.plate}
                      </option>
                    )
                  })}
                </NativeSelect>
              </div>
            )}
            <div className="grid grid-cols-2 gap-2 sm:grid-cols-4">
              {kinds.map(({ kind, icon: Icon }) => {
                return (
                  <button
                    key={kind}
                    type="button"
                    onClick={() => {
                      onChoose(kind, vehicleId)
                    }}
                    className={cn(
                      'flex min-h-24 flex-col items-center justify-center gap-2 rounded-xl border bg-card px-2 py-3 text-center font-semibold',
                      'outline-none hover:border-primary hover:text-primary focus-visible:ring-3 focus-visible:ring-ring/50',
                    )}
                  >
                    <Icon className="size-6" aria-hidden="true" />
                    {t(`kinds.${kind}`)}
                  </button>
                )
              })}
            </div>
          </div>
        )}
      </DialogContent>
    </Dialog>
  )
}

interface ChosenMovementDialogProps {
  kind: MovementKind
  vehicleId: string
  onClose: () => void
}

/** Loads the chosen vehicle (its fuel and km fill the defaults), then shows its capture dialog. */
function ChosenMovementDialog({ kind, vehicleId, onClose }: ChosenMovementDialogProps) {
  const vehicleQuery = useVehicle(vehicleId)

  if (vehicleQuery.data === undefined) {
    return (
      <LoadingDialog
        isError={vehicleQuery.isError}
        onRetry={() => {
          void vehicleQuery.refetch()
        }}
        onClose={onClose}
      />
    )
  }
  return <MovementDialog kind={kind} vehicle={vehicleQuery.data} onClose={onClose} />
}
