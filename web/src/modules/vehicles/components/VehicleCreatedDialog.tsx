'use client'

import { PartyPopper, Plus } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import type { VehicleListItem } from '../models/vehicleListItem'

interface VehicleCreatedDialogProps {
  vehicle: VehicleListItem
  onAddAnother: () => void
  onClose: () => void
}

/** Shown over the new vehicle once it is saved (KB §16.1 celebration): add another one or close. */
export function VehicleCreatedDialog({ vehicle, onAddAnother, onClose }: VehicleCreatedDialogProps) {
  const t = useTranslations('addVehicle.done')

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent>
        <DialogHeader className="items-center text-center">
          <PartyPopper className="size-10 text-primary" aria-hidden="true" />
          <DialogTitle>{t('title', { vehicle: vehicle.lineName })}</DialogTitle>
          <DialogDescription>{t('description')}</DialogDescription>
        </DialogHeader>
        {!vehicle.isInUserName && (
          <p className="rounded-xl bg-info-soft p-4 text-caption text-info-text">{t('transferTip')}</p>
        )}
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onAddAnother}>
            <Plus aria-hidden="true" />
            {t('addAnother')}
          </Button>
          <Button type="button" onClick={onClose}>
            {t('close')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
