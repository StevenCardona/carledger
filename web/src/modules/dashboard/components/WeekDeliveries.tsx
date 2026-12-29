'use client'

import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { HelpTip } from '@/shared/components/HelpTip'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { getInitials } from '@/shared/utils/getInitials'
import { readToday } from '@/shared/utils/readToday'
import { readWeekDay } from '@/shared/utils/parseWeekDays'
import { shortenName } from '@/shared/utils/shortenName'
import type { WeekQuota, WeekQuotaDay, WeekQuotaDayState } from '../models/quotaWeek'

interface WeekDeliveriesProps {
  quotas: WeekQuota[]
}

const hatched = 'bg-[repeating-linear-gradient(135deg,var(--background)_0_5px,var(--border)_5px_6px)]'

const dayColours: Record<WeekQuotaDayState, string> = {
  Paid: 'border-transparent bg-success-soft text-success-text',
  PartlyPaid: 'border-transparent bg-warning-soft text-warning-text',
  NotPaid: 'border-transparent bg-destructive-soft text-destructive-text',
  NotCharged: `text-muted-foreground ${hatched}`,
  Paused: `text-muted-foreground ${hatched}`,
  ToCome: 'bg-background text-muted-foreground',
  NoQuota: 'border-dashed bg-card text-muted-foreground/50',
}

/** "Entregas de esta semana": a square per day of each daily quota; what went normally counts as paid. */
export function WeekDeliveries({ quotas }: WeekDeliveriesProps) {
  const t = useTranslations('home.week')

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
        <h2 className="flex items-center gap-1 text-h3">
          {t('title')}
          <HelpTip text={t('help')} topic={t('title')} />
        </h2>
        <WeekLegend />
      </div>
      {quotas.map((quota) => {
        const name = quota.personName === null ? t('noName') : shortenName(quota.personName)
        const rowContent = (
          <>
            <span className="flex min-w-0 items-center gap-2 font-semibold">
              <span
                className="flex size-8 shrink-0 items-center justify-center rounded-full bg-primary-soft text-caption font-bold text-primary-hover"
                aria-hidden="true"
              >
                {getInitials(name)}
              </span>
              <span className="truncate">{name}</span>
            </span>
            <div className="flex gap-1">
              {quota.days.map((day) => {
                return <WeekDayBox key={day.date} day={day} />
              })}
            </div>
            <span className="flex flex-col items-end tabular-nums">
              <strong className="text-[1.1rem]">{formatCop(quota.paidThisWeek)}</strong>
              {quota.owedThisWeek > 0 && (
                <span className="text-caption text-destructive-text">
                  {t('owes', { amount: formatCop(quota.owedThisWeek) })}
                </span>
              )}
              {quota.owedThisWeek <= 0 && <span className="text-caption text-muted-foreground">{quota.plate}</span>}
            </span>
          </>
        )
        const rowClassName =
          'grid grid-cols-[minmax(0,1fr)_auto] items-center gap-3 border-t py-3 first-of-type:border-t-0 first-of-type:pt-0 sm:grid-cols-[minmax(120px,180px)_auto_1fr] max-sm:[&>div]:col-span-2 max-sm:[&>div]:row-start-2'
        if (quota.personId === null) {
          return (
            <div key={quota.fixedQuotaId} className={rowClassName}>
              {rowContent}
            </div>
          )
        }
        return (
          <Link
            key={quota.fixedQuotaId}
            href={`/people/${quota.personId}`}
            className={cn(rowClassName, 'hover:text-primary')}
          >
            {rowContent}
          </Link>
        )
      })}
    </section>
  )
}

interface WeekDayBoxProps {
  day: WeekQuotaDay
}

function WeekDayBox({ day }: WeekDayBoxProps) {
  const t = useTranslations('home.week')
  const tQuotas = useTranslations('quotas')
  const weekDay = readWeekDay(day.date)
  const isToday = day.date === readToday()
  const stateText = t(`states.${day.state}`)

  return (
    <span
      title={`${tQuotas(`weekDayNames.${weekDay}`)} ${formatDayMonth(day.date)}: ${stateText}`}
      className={cn(
        'flex size-9 items-center justify-center rounded-[10px] border text-caption font-bold',
        dayColours[day.state],
        isToday && 'ring-2 ring-primary',
      )}
    >
      <span aria-hidden="true">{tQuotas(`weekDayInitials.${weekDay}`)}</span>
      <span className="sr-only">
        {tQuotas(`weekDayNames.${weekDay}`)}: {stateText}
      </span>
    </span>
  )
}

/** Pagó · No pagó · No se cobra. */
function WeekLegend() {
  const t = useTranslations('home.week')

  return (
    <span className="flex flex-wrap gap-3 text-caption text-muted-foreground">
      <span className="flex items-center gap-1">
        <span className="size-3.5 rounded border border-success-text bg-success-soft" aria-hidden="true" />
        {t('legendPaid')}
      </span>
      <span className="flex items-center gap-1">
        <span className="size-3.5 rounded border border-destructive-text bg-destructive-soft" aria-hidden="true" />
        {t('legendNotPaid')}
      </span>
      <span className="flex items-center gap-1">
        <span className={cn('size-3.5 rounded border', hatched)} aria-hidden="true" />
        {t('legendOff')}
      </span>
    </span>
  )
}
