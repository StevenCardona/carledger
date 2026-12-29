'use client'

import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import { Dialog, DialogBody, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { VehicleChip } from '@/shared/components/VehicleChip'
import type { MovementWarning } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'

const widthClassNames = {
  normal: 'sm:max-w-[min(48rem,calc(100%-2rem))]',
  wide: 'sm:max-w-[min(56rem,calc(100%-2rem))]',
  full: 'sm:max-w-[min(48rem,calc(100%-2rem))] desktop:max-w-[min(80rem,calc(100%-2rem))]',
}

interface CaptureDialogFrameProps {
  title: string
  vehicle: VehicleDetail
  formId: string
  submitLabel: string
  isPending: boolean
  /** Soft warnings of the last try: the button turns into "Guardar de todos modos". */
  warnings: MovementWarning[]
  /** `wide` for a row with three fields (cuota fija), `full` for two panels (mantenimiento). */
  width?: keyof typeof widthClassNames
  onClose: () => void
  children: ReactNode
}

/** What every capture dialog shares: the vehicle chip, every field in sight and the buttons always visible (D-40). */
export function CaptureDialogFrame({
  title,
  vehicle,
  formId,
  submitLabel,
  isPending,
  warnings,
  width = 'normal',
  onClose,
  children,
}: CaptureDialogFrameProps) {
  const t = useTranslations('capture')
  const tCommon = useTranslations('common')

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent aria-describedby={undefined} className={widthClassNames[width]}>
        <DialogHeader className="flex-row flex-wrap items-center gap-x-4 gap-y-2 pr-10">
          <DialogTitle>{title}</DialogTitle>
          <VehicleChip vehicle={vehicle} />
          <RequiredNote />
        </DialogHeader>
        <DialogBody>{children}</DialogBody>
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
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button type="submit" form={formId} isLoading={isPending} loadingLabel={tCommon('saving')}>
            {warnings.length > 0 ? t('saveAnyway') : submitLabel}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
