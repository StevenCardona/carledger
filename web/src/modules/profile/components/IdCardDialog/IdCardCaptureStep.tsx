'use client'

import { LoaderCircle, ShieldCheck } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { DialogFooter } from '@/components/ui/dialog'
import { DocumentCapture } from '@/shared/components/DocumentCapture/DocumentCapture'

interface IdCardCaptureStepProps {
  front: File | null
  back: File | null
  onFrontChange: (file: File) => void
  onBackChange: (file: File) => void
  isReading: boolean
  errorMessage: string | undefined
  onRead: () => void
  onCancel: () => void
}

/** Step 1: front (required) and back photos, the AI notice (security.md) and "Leer mi cédula". */
export function IdCardCaptureStep({
  front,
  back,
  onFrontChange,
  onBackChange,
  isReading,
  errorMessage,
  onRead,
  onCancel,
}: IdCardCaptureStepProps) {
  const t = useTranslations()

  return (
    <>
      <p className="text-muted-foreground">{t('idCard.captureIntro')}</p>
      <DocumentCapture
        front={front}
        back={back}
        onFrontChange={onFrontChange}
        onBackChange={onBackChange}
        isBackOptional
        disabled={isReading}
      />
      <p className="flex items-start gap-2 text-caption text-muted-foreground">
        <ShieldCheck className="mt-0.5 size-4 shrink-0" aria-hidden="true" />
        {t('idCard.aiNotice')}
      </p>
      {errorMessage !== undefined && (
        <p role="alert" className="rounded-lg bg-destructive-soft p-3 text-caption text-destructive-text">
          {errorMessage}
        </p>
      )}
      <DialogFooter>
        <Button type="button" variant="outline" onClick={onCancel} disabled={isReading}>
          {t('common.cancel')}
        </Button>
        <Button type="button" onClick={onRead} disabled={front === null || isReading}>
          {isReading && <LoaderCircle className="animate-spin" aria-hidden="true" />}
          {isReading ? t('idCard.reading') : t('idCard.read')}
        </Button>
      </DialogFooter>
    </>
  )
}
