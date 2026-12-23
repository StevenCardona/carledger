'use client'

import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { usePersonDocumentImage } from '../hooks/usePersonDocumentImage'
import type { PersonDocument } from '../models/personDetail'
import { DocumentImage } from './DocumentImage'

interface PersonDocumentImagesDialogProps {
  personId: string
  document: PersonDocument
  onClose: () => void
}

/** Front and back of a person's document, loaded with the token only while open. */
export function PersonDocumentImagesDialog({ personId, document, onClose }: PersonDocumentImagesDialogProps) {
  const t = useTranslations('people.documents')

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="sm:max-w-3xl">
        <DialogHeader>
          <DialogTitle>{t(`types.${document.type}`)}</DialogTitle>
          <DialogDescription>
            {t('uploadedOn', { date: formatDate(toBusinessDate(document.uploadedAt)) })}
          </DialogDescription>
        </DialogHeader>
        <div className="grid gap-4 sm:grid-cols-2">
          <DocumentSide personId={personId} documentId={document.documentId} side="front" label={t('front')} />
          <DocumentSide personId={personId} documentId={document.documentId} side="back" label={t('back')} />
        </div>
      </DialogContent>
    </Dialog>
  )
}

interface DocumentSideProps {
  personId: string
  documentId: string
  side: 'front' | 'back'
  label: string
}

function DocumentSide({ personId, documentId, side, label }: DocumentSideProps) {
  const t = useTranslations('people.documents')
  const imageQuery = usePersonDocumentImage(personId, documentId, side)

  return (
    <figure className="flex flex-col gap-2">
      <figcaption className="text-caption font-semibold text-muted-foreground">{label}</figcaption>
      <div className="flex aspect-[3/2] items-center justify-center overflow-hidden rounded-xl bg-muted">
        {imageQuery.isPending && <Skeleton className="size-full" />}
        {imageQuery.isError && (
          <span className="p-4 text-center text-caption text-muted-foreground">
            {side === 'back' ? t('noBack') : t('imageError')}
          </span>
        )}
        {imageQuery.data !== undefined && <DocumentImage image={imageQuery.data} alt={label} />}
      </div>
    </figure>
  )
}
