'use client'

import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'
import { QuotaDay, QuotaDayLegend } from '@/shared/components/FixedQuotaCard/QuotaPeriodStrip'
import type { QuotaPeriods } from '@/shared/models/quotaPeriods'
import { addDays } from '@/shared/utils/addDays'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { readWeekDay } from '@/shared/utils/parseWeekDays'
import { groupPeriodsByWeek } from '../utils/groupPeriodsByWeek'

interface PersonDeliveriesProps {
  periods: QuotaPeriods | undefined
  monthName: string
  today: string
}

/** "Entregas de junio" (wireframe 07b): one row per week with its squares, what came in and quotas met. */
export function PersonDeliveries({ periods, monthName, today }: PersonDeliveriesProps) {
  const t = useTranslations('people.deliveries')
  const tDay = useTranslations('quotas.weekDayInitials')

  if (periods === undefined) {
    return <Skeleton className="h-48 rounded-2xl" />
  }
  const weeks = groupPeriodsByWeek(periods.periods)

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
        <h2 className="text-h3">{t('title', { month: monthName })}</h2>
        <QuotaDayLegend />
      </div>
      {weeks.length === 0 && <p className="text-caption text-muted-foreground">{t('none')}</p>}
      {weeks.map((week) => {
        const isCurrent = week.start <= today && today <= addDays(week.start, 6)
        const lastDate = week.periods[week.periods.length - 1].dueDate
        return (
          <div
            key={week.start}
            className={cn(
              'grid grid-cols-[minmax(0,1fr)_auto] items-center gap-x-4 gap-y-2 border-t py-3 first-of-type:border-t-0 sm:grid-cols-[120px_minmax(0,1fr)_auto]',
              isCurrent && 'rounded-lg bg-primary-soft/40 px-2',
            )}
          >
            <span className="text-caption font-semibold">
              {formatDayMonth(week.periods[0].dueDate)} – {formatDayMonth(lastDate)}
              {isCurrent && <span className="block font-normal text-muted-foreground">{t('thisWeek')}</span>}
            </span>
            <div className="col-span-2 row-start-2 flex flex-wrap gap-1.5 sm:col-span-1 sm:row-start-auto">
              {week.periods.map((period) => {
                return (
                  <QuotaDay
                    key={period.dueDate}
                    period={period}
                    label={tDay(readWeekDay(period.dueDate))}
                    isToday={period.dueDate === today}
                  />
                )
              })}
            </div>
            <span className="row-start-1 text-right sm:row-start-auto">
              <strong className="block">{formatCop(week.paid)}</strong>
              {week.owed > 0 && (
                <span className="text-caption text-destructive-text">
                  {t('owes', { amount: formatCop(week.owed) })}
                </span>
              )}
              {week.owed === 0 && (
                <span className="text-caption text-muted-foreground">
                  {t('met', { met: week.metCount, due: week.dueCount })}
                </span>
              )}
            </span>
          </div>
        )
      })}
    </section>
  )
}
