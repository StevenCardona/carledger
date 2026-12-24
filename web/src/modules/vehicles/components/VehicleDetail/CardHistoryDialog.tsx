'use client'

import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { cn } from '@/lib/utils'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import type { VehicleDocument } from '../../models/vehicleDocument'
import { CardImagesDialog } from './CardImagesDialog'

interface CardHistoryDialogProps {
  vehicleId: string
  /** Newest first. */
  documents: VehicleDocument[]
  onClose: () => void
}

/** Every confirmed card of the vehicle; "Ver" opens its pictures. */
export function CardHistoryDialog({ vehicleId, documents, onClose }: CardHistoryDialogProps) {
  const t = useTranslations('vehicleDetail.card')
  const [shownDocument, setShownDocument] = useState<VehicleDocument | null>(null)

  if (shownDocument !== null) {
    return (
      <CardImagesDialog
        vehicleId={vehicleId}
        document={shownDocument}
        onClose={() => {
          setShownDocument(null)
        }}
      />
    )
  }

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{t('historyTitle')}</DialogTitle>
          <DialogDescription>{t('help')}</DialogDescription>
        </DialogHeader>
        <div>
          {documents.map((document) => {
            return (
              <div key={document.documentId} className="flex items-center gap-3 border-t py-3 first:border-t-0">
                <div className="min-w-0 flex-1">
                  <span
                    className={cn(
                      'rounded-full px-2 py-0.5 text-caption font-semibold',
                      document.isCurrent ? 'bg-success-soft text-success-text' : 'bg-muted text-muted-foreground',
                    )}
                  >
                    {document.isCurrent ? t('current') : t('previous')}
                  </span>
                  <span className="mt-1 block text-caption text-muted-foreground">
                    {t('uploadedOn', { date: formatDate(toBusinessDate(document.uploadedAt)) })}
                  </span>
                </div>
                <Button
                  type="button"
                  size="sm"
                  variant="secondary"
                  onClick={() => {
                    setShownDocument(document)
                  }}
                >
                  {t('view')}
                </Button>
              </div>
            )
          })}
        </div>
      </DialogContent>
    </Dialog>
  )
}
