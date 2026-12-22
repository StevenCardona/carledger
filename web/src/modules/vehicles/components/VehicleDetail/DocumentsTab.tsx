'use client'

import { FileClock, FileText } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { EmptyState } from '@/shared/components/EmptyState'
import { HelpTip } from '@/shared/components/HelpTip'
import { cn } from '@/lib/utils'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { useVehicleDocuments } from '../../hooks/vehicleDetail/useVehicleDocuments'
import type { VehicleDocument } from '../../models/vehicleDocument'
import { CardImagesDialog } from './CardImagesDialog'

interface DocumentsTabProps {
  vehicleId: string
}

/** Documentos: the registration card and its history now; SOAT, técnico-mecánica and taxes arrive with FE-05. */
export function DocumentsTab({ vehicleId }: DocumentsTabProps) {
  const t = useTranslations('vehicleDetail')
  const documentsQuery = useVehicleDocuments(vehicleId)
  const [shownDocument, setShownDocument] = useState<VehicleDocument | null>(null)

  return (
    <div className="grid items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
      <EmptyState icon={FileClock} title={t('comingSoon.legalTitle')} description={t('comingSoon.legalDescription')} />
      <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
        <div className="mb-3 flex items-center justify-between gap-2">
          <h2 className="flex items-center gap-1 text-h3">
            {t('card.title')}
            <HelpTip text={t('card.help')} topic={t('card.title')} />
          </h2>
        </div>
        {documentsQuery.isPending && <Skeleton className="h-24" />}
        {documentsQuery.data?.length === 0 && <p className="text-caption text-muted-foreground">{t('card.empty')}</p>}
        {documentsQuery.data?.map((document) => {
          return (
            <div key={document.documentId} className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0">
              <span className="flex size-9 shrink-0 items-center justify-center rounded-full bg-info-soft text-info-text">
                <FileText className="size-4" aria-hidden="true" />
              </span>
              <div className="min-w-0 flex-1">
                <span
                  className={cn(
                    'rounded-full px-2 py-0.5 text-xs font-semibold',
                    document.isCurrent ? 'bg-success-soft text-success-text' : 'bg-muted text-muted-foreground',
                  )}
                >
                  {document.isCurrent ? t('card.current') : t('card.previous')}
                </span>
                <span className="mt-1 block text-caption text-muted-foreground">
                  {t('card.uploadedOn', { date: formatDate(toBusinessDate(document.uploadedAt)) })}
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
                {t('card.view')}
              </Button>
            </div>
          )
        })}
        <Button asChild variant="outline" size="sm" className="mt-3 w-full">
          <Link href={`/vehicles/${vehicleId}/card`}>{t('menu.newCard')}</Link>
        </Button>
      </section>
      {shownDocument !== null && (
        <CardImagesDialog
          vehicleId={vehicleId}
          document={shownDocument}
          onClose={() => {
            setShownDocument(null)
          }}
        />
      )}
    </div>
  )
}
