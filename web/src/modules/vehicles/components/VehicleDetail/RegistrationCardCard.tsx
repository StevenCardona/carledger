'use client'

import { FileText } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { HelpTip } from '@/shared/components/HelpTip'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { useVehicleDocuments } from '../../hooks/vehicleDetail/useVehicleDocuments'
import { CardHistoryDialog } from './CardHistoryDialog'

interface RegistrationCardCardProps {
  vehicleId: string
}

/** The registration card as one more document card: "Vigente · Verificada", since when, history and a new one. */
export function RegistrationCardCard({ vehicleId }: RegistrationCardCardProps) {
  const t = useTranslations('vehicleDetail.card')
  const documentsQuery = useVehicleDocuments(vehicleId)
  const [isHistoryOpen, setIsHistoryOpen] = useState(false)
  const currentCard = documentsQuery.data?.find((document) => {
    return document.isCurrent
  })

  return (
    <section className="flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card">
      <div className="flex min-w-0 items-center gap-2.5">
        <span className="flex size-9 shrink-0 items-center justify-center rounded-full bg-primary-soft text-primary">
          <FileText className="size-4" aria-hidden="true" />
        </span>
        <h3 className="text-[1.1rem] leading-tight font-bold">{t('title')}</h3>
        <HelpTip text={t('help')} topic={t('title')} />
      </div>
      {documentsQuery.isPending && <Skeleton className="h-12" />}
      {currentCard === undefined && documentsQuery.isSuccess && (
        <span className="text-caption text-muted-foreground">{t('empty')}</span>
      )}
      {currentCard !== undefined && (
        <>
          <div className="flex flex-wrap items-center justify-between gap-2">
            <span className="font-semibold">{t('current')}</span>
            <span className="rounded-full bg-success-soft px-2.5 py-0.5 text-caption font-semibold text-success-text">
              {t('verified')}
            </span>
          </div>
          <span className="text-caption text-muted-foreground">
            {t('since', { date: formatDate(toBusinessDate(currentCard.uploadedAt)) })}
          </span>
        </>
      )}
      <div className="mt-auto flex flex-wrap gap-2">
        <Button
          type="button"
          size="sm"
          variant="secondary"
          className="flex-1"
          disabled={documentsQuery.data === undefined || documentsQuery.data.length === 0}
          onClick={() => {
            setIsHistoryOpen(true)
          }}
        >
          {t('history')}
        </Button>
        <Button asChild size="sm" variant="secondary" className="flex-1">
          <Link href={`/vehicles/${vehicleId}/card`}>{t('uploadNew')}</Link>
        </Button>
      </div>
      {isHistoryOpen && documentsQuery.data !== undefined && (
        <CardHistoryDialog
          vehicleId={vehicleId}
          documents={documentsQuery.data}
          onClose={() => {
            setIsHistoryOpen(false)
          }}
        />
      )}
    </section>
  )
}
