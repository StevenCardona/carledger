'use client'

import { ArrowRight, LoaderCircle, X } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { DocumentCapture } from '@/shared/components/DocumentCapture/DocumentCapture'
import { WizardActions } from './WizardActions'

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
    <section className="flex flex-col rounded-2xl bg-card p-6 shadow-card">
      <h2 className="text-h2">{t('addVehicle.capture.title')}</h2>
      <p className="text-muted-foreground">{t('addVehicle.capture.intro')}</p>
      <div className="mt-6">
        <DocumentCapture
          front={front}
          back={back}
          onFrontChange={onFrontChange}
          onBackChange={onBackChange}
          isBackOptional
          disabled={isReading}
        />
      </div>
      {errorMessage !== undefined && (
        <p role="alert" className="mt-4 rounded-xl bg-destructive-soft p-4 text-caption text-destructive-text">
          {errorMessage}
        </p>
      )}
      <WizardActions
        start={
          <Button variant="outline" asChild>
            <Link href="/vehicles">
              <X aria-hidden="true" />
              {t('common.cancel')}
            </Link>
          </Button>
        }
        end={
          <Button type="button" onClick={onRead} disabled={front === null} aria-busy={isReading}>
            {isReading && <LoaderCircle className="animate-spin" aria-hidden="true" />}
            {isReading ? t('addVehicle.capture.reading') : t('addVehicle.capture.read')}
            {!isReading && <ArrowRight aria-hidden="true" />}
          </Button>
        }
      />
    </section>
  )
}
