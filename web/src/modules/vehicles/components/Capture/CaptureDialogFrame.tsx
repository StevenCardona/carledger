'use client'

import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import type { MovementWarning } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'

interface CaptureDialogFrameProps {
  title: string
  vehicle: VehicleDetail
  formId: string
  submitLabel: string
  isPending: boolean
  /** Soft warnings of the last try: the button turns into "Guardar de todos modos". */
  warnings: MovementWarning[]
  onClose: () => void
  children: ReactNode
}

/** What every capture dialog shares (wireframe 11): the vehicle chip, the form and one big save button. */
export function CaptureDialogFrame({
  title,
  vehicle,
  formId,
  submitLabel,
  isPending,
  warnings,
  onClose,
  children,
}: CaptureDialogFrameProps) {
  const t = useTranslations('capture')

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="max-h-[90dvh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
        </DialogHeader>
        <span className="self-start rounded-full bg-primary px-3 py-1 text-caption font-semibold text-primary-foreground">
          {vehicle.makeName} {vehicle.lineName} · {vehicle.plate}
        </span>
        {children}
        {warnings.length > 0 && (
          <div
            role="alert"
            className="flex flex-col gap-1 rounded-xl bg-warning-soft p-3 text-caption text-warning-text"
          >
            <strong>{t('warningsTitle')}</strong>
            {warnings.map((warning) => {
              return <span key={warning.code}>{warning.detail}</span>
            })}
          </div>
        )}
        <DialogFooter>
          <Button type="submit" form={formId} className="w-full" disabled={isPending}>
            {warnings.length > 0 ? t('saveAnyway') : submitLabel}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
