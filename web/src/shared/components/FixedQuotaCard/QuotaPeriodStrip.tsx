'use client'

import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'
import { useQuotaPeriods } from '@/shared/hooks/useQuotaPeriods'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaPeriod } from '@/shared/models/quotaPeriods'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { formatShortMonth } from '@/shared/utils/formatMonthYear'
import { readStripStart } from '@/shared/utils/readStripStart'
import { readWeekDay } from '@/shared/utils/parseWeekDays'

interface QuotaPeriodStripProps {
  quota: FixedQuota
  today: string
}

/** The last quotas as coloured squares: paid, not paid, not charged (wireframe 06, Cuotas). */
export function QuotaPeriodStrip({ quota, today }: QuotaPeriodStripProps) {
  const t = useTranslations('quotas')
  const periodsQuery = useQuotaPeriods(quota.id, readStripStart(quota.frequency, today))

  const readLabel = (period: QuotaPeriod): string => {
    if (quota.frequency === 'Daily') {
      return t(`weekDayInitials.${readWeekDay(period.dueDate)}`)
    }
    if (quota.frequency === 'Monthly') {
      const [year, month] = period.dueDate.split('-').map(Number)
      return formatShortMonth(year, month)
    }
    return formatDayMonth(period.dueDate)
  }

  if (periodsQuery.isPending) {
    return <Skeleton className="h-10" />
  }
  if (periodsQuery.isError || periodsQuery.data.periods.length === 0) {
    return null
  }

  return (
    <div className="flex flex-col gap-1.5">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <span className="text-caption text-muted-foreground">
          {quota.frequency === 'Daily' ? t('strip.lastDays') : t('strip.lastPeriods')}
        </span>
        <QuotaDayLegend />
      </div>
      <div className="flex flex-wrap gap-1.5">
        {periodsQuery.data.periods.map((period) => {
          return (
            <QuotaDay
              key={period.dueDate}
              period={period}
              label={readLabel(period)}
              isToday={period.dueDate === today}
            />
          )
        })}
      </div>
    </div>
  )
}

interface QuotaDayProps {
  period: QuotaPeriod
  label: string
  isToday: boolean
}

const stateColours = {
  Paid: 'bg-success-soft text-success-text',
  PartlyPaid: 'bg-warning-soft text-warning-text',
  NotPaid: 'bg-destructive-soft text-destructive-text',
  NotApplicable: 'bg-muted text-muted-foreground',
  Paused: 'bg-muted text-muted-foreground',
}

/** One quota: its colour says what happened and the title says it in words. */
export function QuotaDay({ period, label, isToday }: QuotaDayProps) {
  const t = useTranslations('quotas')

  return (
    <span
      title={t('strip.dayTitle', { date: formatDayMonth(period.dueDate), state: t(`periodStates.${period.state}`) })}
      className={cn(
        'flex h-8 min-w-8 items-center justify-center rounded-md px-1.5 text-caption font-bold',
        stateColours[period.state],
        isToday && 'ring-2 ring-primary ring-offset-1',
      )}
    >
      <span aria-hidden="true">{label}</span>
      <span className="sr-only">
        {formatDayMonth(period.dueDate)}: {t(`periodStates.${period.state}`)}
      </span>
    </span>
  )
}

/** Pagó · No pagó · No se cobra. */
export function QuotaDayLegend() {
  const t = useTranslations('quotas')

  return (
    <span className="flex flex-wrap gap-3 text-caption text-muted-foreground">
      <span className="flex items-center gap-1">
        <span className="size-3 rounded-sm bg-success" aria-hidden="true" />
        {t('legend.paid')}
      </span>
      <span className="flex items-center gap-1">
        <span className="size-3 rounded-sm bg-destructive" aria-hidden="true" />
        {t('legend.notPaid')}
      </span>
      <span className="flex items-center gap-1">
        <span className="size-3 rounded-sm bg-muted" aria-hidden="true" />
        {t('legend.off')}
      </span>
    </span>
  )
}
