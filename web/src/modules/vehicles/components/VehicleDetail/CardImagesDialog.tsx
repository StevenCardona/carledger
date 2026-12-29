'use client'

import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { useVehicleDocumentImage } from '../../hooks/vehicleDetail/useVehicleDocumentImage'
import type { DocumentSide, VehicleDocument } from '../../models/vehicleDocument'
import { PhotoImage } from '@/shared/components/PhotoImage'

interface CardImagesDialogProps {
  vehicleId: string
  document: VehicleDocument
  onClose: () => void
}

/** Front and back of one registration card, loaded with the token only while the dialog is open. */
export function CardImagesDialog({ vehicleId, document, onClose }: CardImagesDialogProps) {
  const t = useTranslations('vehicleDetail.card')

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
          <DialogTitle>{t('dialogTitle')}</DialogTitle>
          <DialogDescription>
            {t('uploadedOn', { date: formatDate(toBusinessDate(document.uploadedAt)) })}
          </DialogDescription>
        </DialogHeader>
        <div className="grid gap-4 sm:grid-cols-2">
          <CardSide vehicleId={vehicleId} documentId={document.documentId} side="front" label={t('front')} />
          <CardSide vehicleId={vehicleId} documentId={document.documentId} side="back" label={t('back')} />
        </div>
      </DialogContent>
    </Dialog>
  )
}

interface CardSideProps {
  vehicleId: string
  documentId: string
  side: DocumentSide
  label: string
}

function CardSide({ vehicleId, documentId, side, label }: CardSideProps) {
  const t = useTranslations('vehicleDetail.card')
  const imageQuery = useVehicleDocumentImage(vehicleId, documentId, side)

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
        {imageQuery.data !== undefined && <PhotoImage photo={imageQuery.data} alt={label} />}
      </div>
    </figure>
  )
}
