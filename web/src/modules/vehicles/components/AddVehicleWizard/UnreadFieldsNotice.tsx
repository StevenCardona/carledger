'use client'

import { Camera, TriangleAlert } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import type { MustMatchField } from '../../models/cardReading'

interface UnreadFieldsNoticeProps {
  unreadFields: MustMatchField[]
  onRetakePhotos: () => void
}

/** The AI could not read some must-match fields: the vehicle cannot be created until another photo reads them (D-38). */
export function UnreadFieldsNotice({ unreadFields, onRetakePhotos }: UnreadFieldsNoticeProps) {
  const t = useTranslations('addVehicle.form')
  const fieldNames = unreadFields
    .map((field) => {
      return t(field)
    })
    .join(', ')

  return (
    <div
      role="alert"
      className="flex flex-col gap-3 rounded-lg bg-warning-soft p-4 text-warning-text sm:flex-row sm:items-center"
    >
      <TriangleAlert className="size-6 shrink-0" aria-hidden="true" />
      <div className="flex-1">
        <p className="font-semibold">{t('unreadTitle', { fields: fieldNames })}</p>
        <p className="text-caption">{t('unreadDescription')}</p>
      </div>
      <Button type="button" variant="outline" onClick={onRetakePhotos}>
        <Camera aria-hidden="true" />
        {t('retakePhoto')}
      </Button>
    </div>
  )
}
