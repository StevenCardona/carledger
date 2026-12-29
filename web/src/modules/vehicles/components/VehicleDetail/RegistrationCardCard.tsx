'use client'

import { FileText } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { Badge } from '@/shared/components/Badge'
import { DocumentCard } from '@/shared/components/DocumentCard'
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
    <>
      <DocumentCard
        icon={FileText}
        title={t('title')}
        help={t('help')}
        headline={currentCard === undefined ? undefined : t('current')}
        badge={<Badge tone="success">{t('verified')}</Badge>}
        detail={
          <>
            {documentsQuery.isPending && <Skeleton className="h-12" />}
            {currentCard === undefined && documentsQuery.isSuccess && t('empty')}
            {currentCard !== undefined && t('since', { date: formatDate(toBusinessDate(currentCard.uploadedAt)) })}
          </>
        }
        actions={
          <>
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
          </>
        }
      />
      {isHistoryOpen && documentsQuery.data !== undefined && (
        <CardHistoryDialog
          vehicleId={vehicleId}
          documents={documentsQuery.data}
          onClose={() => {
            setIsHistoryOpen(false)
          }}
        />
      )}
    </>
  )
}
