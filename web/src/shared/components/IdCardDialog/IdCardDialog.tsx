'use client'

import { useTranslations } from 'next-intl'
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import type { IdCardFlow } from '@/shared/hooks/idCard/useIdCardFlow'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import type { IdCardReviewValues } from '@/shared/schemas/idCardReviewSchema'
import { IdCardCaptureStep } from './IdCardCaptureStep'
import { IdCardReviewStep } from './IdCardReviewStep'

interface IdCardDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  /** From `useIdCardFlow` in the screen that opens the dialog. */
  flow: IdCardFlow
  /** The cédula was confirmed; the dialog is already closed. */
  onConfirmed: () => void
}

/** Upload the user's cédula: photos first, then the fields read by the AI to check and confirm (Perfil, add vehicle). */
export function IdCardDialog({ open, onOpenChange, flow, onConfirmed }: IdCardDialogProps) {
  const t = useTranslations('idCard')
  const apiErrorMessage = useApiErrorMessage()

  const handleOpenChange = (isOpen: boolean) => {
    onOpenChange(isOpen)
    if (!isOpen) {
      flow.reset()
    }
  }

  const handleRead = () => {
    // A failed reading is shown inside the dialog (readError), so nothing else happens here.
    flow.read().catch(() => {})
  }

  const handleConfirm = async (reviewedFields: IdCardReviewValues) => {
    try {
      await flow.confirm(reviewedFields)
    } catch {
      return
    }
    handleOpenChange(false)
    onConfirmed()
  }

  return (
    <Dialog open={open} onOpenChange={handleOpenChange}>
      <DialogContent className="max-h-[90dvh] overflow-y-auto sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
        </DialogHeader>
        {flow.reading === null && (
          <IdCardCaptureStep
            front={flow.front}
            back={flow.back}
            onFrontChange={flow.setFront}
            onBackChange={flow.setBack}
            isReading={flow.isReading}
            errorMessage={readErrorText(flow.readError, apiErrorMessage)}
            onRead={handleRead}
            onCancel={() => {
              handleOpenChange(false)
            }}
          />
        )}
        {flow.reading !== null && (
          <IdCardReviewStep
            reading={flow.reading}
            isConfirming={flow.isConfirming}
            errorMessage={readErrorText(flow.confirmError, apiErrorMessage)}
            onConfirm={(reviewedFields) => {
              void handleConfirm(reviewedFields)
            }}
            onBack={flow.backToPhotos}
          />
        )}
      </DialogContent>
    </Dialog>
  )
}

function readErrorText(error: Error | null, apiErrorMessage: (error: unknown) => string): string | undefined {
  if (error === null) {
    return undefined
  }
  return apiErrorMessage(error)
}
