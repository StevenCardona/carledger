'use client'

import { ArrowRight, LoaderCircle, ShieldCheck } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { DocumentCapture } from '@/shared/components/DocumentCapture/DocumentCapture'

interface CardCaptureStepProps {
  front: File | null
  back: File | null
  onFrontChange: (file: File) => void
  onBackChange: (file: File) => void
  isReading: boolean
  errorMessage: string | undefined
  onRead: () => void
}

/** Step 1 (wireframe 05a): front and back of the registration card, then the AI reads it. */
export function CardCaptureStep({
  front,
  back,
  onFrontChange,
  onBackChange,
  isReading,
  errorMessage,
  onRead,
}: CardCaptureStepProps) {
  const t = useTranslations()

  return (
    <section className="flex flex-col gap-5 rounded-xl bg-card p-4 shadow-card sm:p-6">
      <div>
        <h2 className="text-h2">{t('addVehicle.capture.title')}</h2>
        <p className="mt-1 text-muted-foreground">{t('addVehicle.capture.intro')}</p>
      </div>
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
        {t('addVehicle.capture.aiNotice')}
      </p>
      {errorMessage !== undefined && (
        <p role="alert" className="rounded-lg bg-destructive-soft p-3 text-caption text-destructive-text">
          {errorMessage}
        </p>
      )}
      <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
        <Button variant="outline" asChild>
          <Link href="/vehicles">{t('common.cancel')}</Link>
        </Button>
        <Button type="button" onClick={onRead} disabled={front === null} aria-busy={isReading}>
          {isReading && <LoaderCircle className="animate-spin" aria-hidden="true" />}
          {isReading ? t('addVehicle.capture.reading') : t('addVehicle.capture.read')}
          {!isReading && <ArrowRight aria-hidden="true" />}
        </Button>
      </div>
    </section>
  )
}
