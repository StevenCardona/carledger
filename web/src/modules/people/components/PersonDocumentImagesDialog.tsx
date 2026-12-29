'use client'

import { useTranslations } from 'next-intl'
import { DocumentImagesDialog } from '@/shared/components/DocumentImagesDialog'
import { usePersonDocumentImage } from '../hooks/usePersonDocumentImage'
import type { PersonDocument } from '../models/personDetail'

interface PersonDocumentImagesDialogProps {
  personId: string
  document: PersonDocument
  onClose: () => void
}

/** Front and back of a person's document, loaded with the token only while open. */
export function PersonDocumentImagesDialog({ personId, document, onClose }: PersonDocumentImagesDialogProps) {
  const t = useTranslations('people.documents')
  const frontQuery = usePersonDocumentImage(personId, document.documentId, 'front')
  const backQuery = usePersonDocumentImage(personId, document.documentId, 'back')

  return (
    <DocumentImagesDialog
      title={t(`types.${document.type}`)}
      uploadedAt={document.uploadedAt}
      front={frontQuery}
      back={backQuery}
      onClose={onClose}
    />
  )
}
