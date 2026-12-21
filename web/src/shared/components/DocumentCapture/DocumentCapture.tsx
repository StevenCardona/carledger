'use client'

import { Lightbulb } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { CaptureTile } from './CaptureTile'

interface DocumentCaptureProps {
  front: File | null
  back: File | null
  onFrontChange: (file: File) => void
  onBackChange: (file: File) => void
  /** The back is optional when a single PDF can carry both sides (cédula, licence). */
  isBackOptional: boolean
  disabled?: boolean
}

/** Front and back photos of a document (cédula, licence, registration card), with the lighting tip. */
export function DocumentCapture({
  front,
  back,
  onFrontChange,
  onBackChange,
  isBackOptional,
  disabled = false,
}: DocumentCaptureProps) {
  const t = useTranslations('documentCapture')

  return (
    <div className="flex flex-col gap-4">
      <div className="flex flex-col gap-4 sm:flex-row">
        <CaptureTile
          label={t('front')}
          isOptional={false}
          file={front}
          onFileChange={onFrontChange}
          disabled={disabled}
        />
        <CaptureTile
          label={t('back')}
          isOptional={isBackOptional}
          file={back}
          onFileChange={onBackChange}
          disabled={disabled}
        />
      </div>
      <p className="flex items-start gap-2 rounded-xl bg-info-soft p-4 text-caption text-info-text">
        <Lightbulb className="mt-0.5 size-4 shrink-0 text-info" aria-hidden="true" />
        {t('tip')}
      </p>
    </div>
  )
}
