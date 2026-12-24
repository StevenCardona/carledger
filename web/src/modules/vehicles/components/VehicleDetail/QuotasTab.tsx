'use client'

import { CalendarClock, Lightbulb, Plus } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { FixedQuotaCard } from '@/shared/components/FixedQuotaCard/FixedQuotaCard'
import { HelpTip } from '@/shared/components/HelpTip'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { readToday } from '@/shared/utils/readToday'
import { useVehicleQuotas } from '../../hooks/vehicleDetail/useVehicleQuotas'
import type { ModalityEntry } from '../../models/vehicleCatalog'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { suggestQuota, type QuotaPreset } from '../../utils/suggestQuota'
import { FixedQuotaDialog } from './FixedQuotaDialog'

interface QuotasTabProps {
  vehicle: VehicleDetail
  modality: ModalityEntry | undefined
}

/** Cuotas (wireframe 06): what they pay you and what you pay, each with its balance and one-tap novedades. */
export function QuotasTab({ vehicle, modality }: QuotasTabProps) {
  const t = useTranslations('vehicleDetail.quotas')
  const apiErrorMessage = useApiErrorMessage()
  const quotasQuery = useVehicleQuotas(vehicle.id)
  const [today] = useState(readToday)
  const [dialog, setDialog] = useState<{ preset: QuotaPreset | null } | null>(null)
  const [showsEnded, setShowsEnded] = useState(false)
  const quotas = quotasQuery.data ?? []
  const openQuotas = quotas.filter((quota) => {
    return quota.status !== 'Ended'
  })
  const endedQuotas = quotas.filter((quota) => {
    return quota.status === 'Ended'
  })
  const suggestions = suggestQuota(modality).filter((suggestion) => {
    return suggestion.preset === null || openQuotas.length === 0 || suggestion.kind === 'rodamiento'
  })
  const hasRodamiento = openQuotas.some((quota) => {
    return quota.direction === 'Outgoing'
  })

  return (
    <div className="flex flex-col gap-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div>
          <h2 className="flex items-center gap-1 text-h3">
            {t('title')}
            <HelpTip text={t('help')} topic={t('title')} />
          </h2>
          <span className="text-caption text-muted-foreground">{t('subtitle')}</span>
        </div>
        <Button
          type="button"
          onClick={() => {
            setDialog({ preset: null })
          }}
        >
          <Plus aria-hidden="true" />
          {t('new')}
        </Button>
      </div>
      {suggestions
        .filter((suggestion) => {
          return !(suggestion.kind === 'rodamiento' && hasRodamiento)
        })
        .map((suggestion) => {
          return (
            <div
              key={suggestion.kind}
              className="flex flex-wrap items-center gap-3 rounded-xl bg-info-soft p-4 text-info-text"
            >
              <Lightbulb className="size-5 shrink-0" aria-hidden="true" />
              <p className="min-w-0 flex-1 text-caption">{t(`suggestions.${suggestion.kind}`)}</p>
              {suggestion.preset !== null && (
                <Button
                  type="button"
                  size="sm"
                  variant="secondary"
                  onClick={() => {
                    setDialog({ preset: suggestion.preset })
                  }}
                >
                  {t('useSuggestion')}
                </Button>
              )}
            </div>
          )
        })}
      {quotasQuery.isPending && <Skeleton className="h-56 rounded-2xl" />}
      {quotasQuery.isError && (
        <ErrorState
          message={apiErrorMessage(quotasQuery.error)}
          onRetry={() => {
            void quotasQuery.refetch()
          }}
        />
      )}
      {quotasQuery.isSuccess && openQuotas.length === 0 && (
        <EmptyState icon={CalendarClock} title={t('emptyTitle')} description={t('emptyDescription')} />
      )}
      {openQuotas.length > 0 && (
        <div className="grid grid-cols-[repeat(auto-fill,minmax(300px,1fr))] gap-4">
          {openQuotas.map((quota) => {
            return <FixedQuotaCard key={quota.id} quota={quota} today={today} showsPlate={false} />
          })}
        </div>
      )}
      {endedQuotas.length > 0 && (
        <div className="flex flex-col gap-3">
          <Button
            type="button"
            variant="link"
            className="self-start px-0"
            aria-expanded={showsEnded}
            onClick={() => {
              setShowsEnded(!showsEnded)
            }}
          >
            {showsEnded ? t('hideEnded') : t('showEnded', { count: endedQuotas.length })}
          </Button>
          {showsEnded && (
            <div className="grid grid-cols-[repeat(auto-fill,minmax(300px,1fr))] gap-4">
              {endedQuotas.map((quota) => {
                return <FixedQuotaCard key={quota.id} quota={quota} today={today} showsPlate={false} />
              })}
            </div>
          )}
        </div>
      )}
      {dialog !== null && (
        <FixedQuotaDialog
          vehicle={vehicle}
          preset={dialog.preset}
          onClose={() => {
            setDialog(null)
          }}
        />
      )}
    </div>
  )
}
