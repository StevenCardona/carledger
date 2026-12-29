'use client'

import { HandCoins } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'
import { QuotaDay, QuotaDayLegend } from '@/shared/components/FixedQuotaCard/QuotaPeriodStrip'
import { useQuotaTerms } from '@/shared/hooks/useQuotaTerms'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaPeriod, QuotaPeriods } from '@/shared/models/quotaPeriods'
import { addDays } from '@/shared/utils/addDays'
import { applyDebtPayments } from '@/shared/utils/applyDebtPayments'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { readWeekDay } from '@/shared/utils/parseWeekDays'
import { readQuotaEntryTypes } from '@/shared/utils/readQuotaEntryTypes'
import { groupPeriodsByWeek } from '../utils/groupPeriodsByWeek'

interface PersonDeliveriesProps {
  quota: FixedQuota
  periods: QuotaPeriods | undefined
  monthName: string
  today: string
  /** Only when the person pays more than one quota. */
  showsPlate: boolean
  onRegister: () => void
  onSelectDay: (period: QuotaPeriod) => void
}

/** "Entregas de junio" (D-43): one row per week; tapping a day records what happened with it. */
export function PersonDeliveries({
  quota,
  periods,
  monthName,
  today,
  showsPlate,
  onRegister,
  onSelectDay,
}: PersonDeliveriesProps) {
  const t = useTranslations('people.deliveries')
  const tDay = useTranslations('quotas.weekDayInitials')
  const terms = useQuotaTerms(quota)

  if (periods === undefined) {
    return <Skeleton className="h-48 rounded-2xl" />
  }
  const weeks = groupPeriodsByWeek(applyDebtPayments(periods.periods, periods.quota))

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div>
          <h2 className="text-h3">{t('title', { month: monthName })}</h2>
          <p className="text-caption text-muted-foreground">{showsPlate ? `${quota.plate} · ${terms}` : terms}</p>
        </div>
        <Button type="button" onClick={onRegister} className="max-sm:w-full">
          <HandCoins aria-hidden="true" />
          {t('register')}
        </Button>
      </div>
      <div className="my-3 flex flex-wrap items-center justify-between gap-2">
        <p className="text-caption text-muted-foreground">{t('tapADay')}</p>
        <QuotaDayLegend />
      </div>
      {weeks.length === 0 && <p className="text-caption text-muted-foreground">{t('none')}</p>}
      {weeks.map((week) => {
        const isCurrent = week.start <= today && today <= addDays(week.start, 6)
        const firstDate = week.periods[0].dueDate
        const lastDate = week.periods[week.periods.length - 1].dueDate
        return (
          <div
            key={week.start}
            className={cn(
              'grid grid-cols-[minmax(0,1fr)_auto] items-center gap-x-4 gap-y-2 border-t py-3 sm:grid-cols-[120px_minmax(0,1fr)_auto]',
              isCurrent && 'rounded-lg bg-primary-soft/40 px-2',
            )}
          >
            <span className="col-start-1 row-start-1 text-caption font-semibold sm:col-start-auto sm:row-start-auto">
              {firstDate === lastDate
                ? formatDayMonth(firstDate)
                : `${formatDayMonth(firstDate)} – ${formatDayMonth(lastDate)}`}
              {isCurrent && <span className="block font-normal text-muted-foreground">{t('thisWeek')}</span>}
            </span>
            <div className="col-span-2 row-start-2 flex flex-wrap gap-1 sm:col-span-1 sm:row-start-auto sm:gap-1.5">
              {week.periods.map((period) => {
                const canRecord = readQuotaEntryTypes(quota, period).length > 0
                return (
                  <QuotaDay
                    key={period.dueDate}
                    period={period}
                    label={tDay(readWeekDay(period.dueDate))}
                    isToday={period.dueDate === today}
                    onSelect={
                      canRecord
                        ? () => {
                            onSelectDay(period)
                          }
                        : undefined
                    }
                  />
                )
              })}
            </div>
            <span className="col-start-2 row-start-1 text-right sm:col-start-auto sm:row-start-auto">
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
