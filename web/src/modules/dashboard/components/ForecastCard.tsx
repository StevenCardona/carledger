'use client'

import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { ErrorState } from '@/shared/components/ErrorState'
import { HelpTip } from '@/shared/components/HelpTip'
import { MovementIcon } from '@/shared/components/Figures/MovementIcon'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { readToday } from '@/shared/utils/readToday'
import { useForecast } from '../hooks/useForecast'

/** "Vas a necesitar": documents and quotas to pay in the next 30 days, with what was paid last time. */
export function ForecastCard() {
  const t = useTranslations('home.forecast')
  const tObligation = useTranslations('obligationTypes')
  const forecastQuery = useForecast()
  const forecast = forecastQuery.data
  const today = readToday()

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card">
      <h2 className="mb-3 flex items-center gap-1 text-h3">
        {t('title')}
        <HelpTip text={t('help')} topic={t('title')} />
      </h2>
      {forecastQuery.isPending && <Skeleton className="h-32" />}
      {forecast === undefined && forecastQuery.isError && (
        <ErrorState
          onRetry={() => {
            void forecastQuery.refetch()
          }}
        />
      )}
      {forecast !== undefined && forecast.items.length === 0 && (
        <p className="text-caption text-muted-foreground">{t('nothing')}</p>
      )}
      {forecast !== undefined && forecast.items.length > 0 && (
        <>
          {forecast.items.map((item, itemIndex) => {
            const title =
              item.kind === 'Quota'
                ? t('quota', { name: item.counterpartyName ?? '' })
                : tObligation(item.obligationType ?? 'Soat')
            const when = item.date < today ? t('overdue') : formatDayMonth(item.date)
            return (
              <div
                key={itemIndex}
                className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0 first-of-type:pt-0"
              >
                <MovementIcon category={item.kind === 'Quota' ? 'money' : 'legal'} />
                <div className="min-w-0 flex-1">
                  <div className="truncate font-semibold">{title}</div>
                  <span className="text-caption text-muted-foreground">
                    {item.plate} · {when}
                  </span>
                </div>
                {item.amount !== null && <strong className="tabular-nums">{formatCop(item.amount)}</strong>}
                {item.amount === null && <span className="text-muted-foreground">{t('noAmount')}</span>}
              </div>
            )
          })}
          <div className="mt-1 flex items-center justify-between border-t pt-3">
            <span className="text-muted-foreground">{t('total')}</span>
            <strong className="text-[1.1rem] tabular-nums">{formatCop(forecast.total)}</strong>
          </div>
          <p className="mt-1 text-caption text-muted-foreground">{t('basis')}</p>
        </>
      )}
    </section>
  )
}
