'use client'

import { useTranslations } from 'next-intl'
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import type { IdCardReviewValues } from '../../schemas/idCardReviewSchema'
import type { IdCard } from '../../models/idCard'
import { IdCardCaptureStep } from './IdCardCaptureStep'
import { IdCardReviewStep } from './IdCardReviewStep'

interface IdCardDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  front: File | null
  back: File | null
  reading: IdCard | null
  onFrontChange: (file: File) => void
  onBackChange: (file: File) => void
  onRead: () => void
  onConfirm: (reviewedFields: IdCardReviewValues) => void
  onBackToPhotos: () => void
  isReading: boolean
  isConfirming: boolean
  readErrorMessage: string | undefined
  confirmErrorMessage: string | undefined
}

/** Upload the cédula: photos first, then the fields read by the AI to check and confirm. */
export function IdCardDialog({
  open,
  onOpenChange,
  front,
  back,
  reading,
  onFrontChange,
  onBackChange,
  onRead,
  onConfirm,
  onBackToPhotos,
  isReading,
  isConfirming,
  readErrorMessage,
  confirmErrorMessage,
}: IdCardDialogProps) {
  const t = useTranslations('idCard')

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-h-[90dvh] overflow-y-auto sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
        </DialogHeader>
        {reading === null && (
          <IdCardCaptureStep
            front={front}
            back={back}
            onFrontChange={onFrontChange}
            onBackChange={onBackChange}
            isReading={isReading}
            errorMessage={readErrorMessage}
            onRead={onRead}
            onCancel={() => {
              onOpenChange(false)
            }}
          />
        )}
        {reading !== null && (
          <IdCardReviewStep
            reading={reading}
            isConfirming={isConfirming}
            errorMessage={confirmErrorMessage}
            onConfirm={onConfirm}
            onBack={onBackToPhotos}
          />
        )}
      </DialogContent>
    </Dialog>
  )
}
