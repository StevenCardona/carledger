'use client'

import { useTranslations } from 'next-intl'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { DocumentCapture } from '@/shared/components/DocumentCapture/DocumentCapture'
import type { UploadedDocumentType } from '../models/personDetail'

interface DocumentPhotoPickerProps {
  type: UploadedDocumentType
  front: File | null
  back: File | null
  onTypeChange: (type: UploadedDocumentType) => void
  onFrontChange: (file: File) => void
  onBackChange: (file: File) => void
  disabled: boolean
}

/** "¿Cédula o licencia?" and its front and back photos. */
export function DocumentPhotoPicker({
  type,
  front,
  back,
  onTypeChange,
  onFrontChange,
  onBackChange,
  disabled,
}: DocumentPhotoPickerProps) {
  const t = useTranslations('people.photo')

  return (
    <div className="flex flex-col gap-3">
      <span id="person-document-type" className="text-caption font-semibold">
        {t('which')}
      </span>
      <ChoiceChips
        labelledBy="person-document-type"
        value={type}
        options={[
          { value: 'IdentityCard', label: t('IdentityCard') },
          { value: 'DrivingLicence', label: t('DrivingLicence') },
        ]}
        onChange={onTypeChange}
        disabled={disabled}
      />
      <DocumentCapture
        front={front}
        back={back}
        onFrontChange={onFrontChange}
        onBackChange={onBackChange}
        isBackOptional
        disabled={disabled}
      />
    </div>
  )
}
