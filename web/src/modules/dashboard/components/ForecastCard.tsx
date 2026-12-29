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

/** "Lo que te toca pagar" (D-44): the next 30 days, in red because it is money out; the list scrolls inside. */
export function ForecastCard() {
  const t = useTranslations('home.forecast')
  const tObligation = useTranslations('obligationTypes')
  const forecastQuery = useForecast()
  const forecast = forecastQuery.data
  const today = readToday()

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card">
      <h2 className="flex items-center gap-1 text-h3">
        {t('title')}
        <HelpTip text={t('help')} topic={t('title')} />
      </h2>
      <p className="mb-3 text-caption text-muted-foreground">{t('period')}</p>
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
          <ul
            // Reachable with the keyboard, so it can be scrolled without a mouse.
            tabIndex={0}
            aria-label={t('title')}
            className="-mr-2 max-h-72 overflow-y-auto pr-2 outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
          >
            {forecast.items.map((item, itemIndex) => {
              const title =
                item.kind === 'Quota'
                  ? t('quota', { name: item.counterpartyName ?? '' })
                  : tObligation(item.obligationType ?? 'Soat')
              const when = item.date < today ? t('overdue') : formatDayMonth(item.date)
              return (
                <li key={itemIndex} className="flex items-center gap-3 border-t py-3 first:border-t-0 first:pt-0">
                  <MovementIcon category={item.kind === 'Quota' ? 'other' : 'legal'} />
                  <div className="min-w-0 flex-1">
                    <div className="font-semibold">{title}</div>
                    <span className="text-caption text-muted-foreground">
                      {item.plate} · {when}
                    </span>
                  </div>
                  {item.amount !== null && (
                    <strong className="text-destructive-text tabular-nums">{formatCop(item.amount)}</strong>
                  )}
                  {item.amount === null && <span className="text-muted-foreground">{t('noAmount')}</span>}
                </li>
              )
            })}
          </ul>
          <div className="flex items-center justify-between border-t pt-3">
            <span className="text-muted-foreground">{t('total')}</span>
            <strong className="text-[1.1rem] text-destructive-text tabular-nums">{formatCop(forecast.total)}</strong>
          </div>
        </>
      )}
    </section>
  )
}
