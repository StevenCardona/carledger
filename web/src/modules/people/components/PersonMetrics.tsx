'use client'

import { AlertTriangle, CalendarCheck, CalendarRange, HandCoins } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { HelpTip } from '@/shared/components/HelpTip'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { PersonSummary } from '../models/personSummary'

interface PersonMetricsProps {
  summary: PersonSummary
}

const shownOwedDates = 3

/** Four figures of the month (wireframe 07b): delivered, quotas met, owes today and delivered this year. */
export function PersonMetrics({ summary }: PersonMetricsProps) {
  const t = useTranslations('people.metrics')
  const monthName = formatMonthYear(summary.year, summary.month).split(' ')[0].toLowerCase()
  const metPercent = summary.quotasDue === 0 ? 0 : Math.round((summary.quotasMet / summary.quotasDue) * 100)
  const owedText =
    summary.owedDates.length > shownOwedDates
      ? t('owedCount', { count: summary.owedDates.length })
      : summary.owedDates.map(formatDayMonth).join(', ')

  return (
    <div className="grid grid-cols-2 gap-3 lg:grid-cols-4">
      <MetricCard
        icon={<HandCoins className="size-4" aria-hidden="true" />}
        label={t('delivered', { month: monthName })}
      >
        <strong className="text-h2">{formatCop(summary.deliveredAmount)}</strong>
        <span className="text-caption text-muted-foreground">{t('deliveredFoot')}</span>
      </MetricCard>
      <MetricCard
        icon={<CalendarCheck className="size-4" aria-hidden="true" />}
        label={t('met')}
        help={<HelpTip text={t('metHelp')} topic={t('met')} />}
      >
        <strong className="text-h2">
          {summary.quotasMet}{' '}
          <span className="text-base font-normal text-muted-foreground">{t('of', { count: summary.quotasDue })}</span>
        </strong>
        <div className="my-1.5 h-2 overflow-hidden rounded-full bg-muted" aria-hidden="true">
          <div className="h-full rounded-full bg-success" style={{ width: `${metPercent}%` }} />
        </div>
      </MetricCard>
      <MetricCard
        icon={<AlertTriangle className="size-4" aria-hidden="true" />}
        label={t('owes')}
        help={<HelpTip text={t('owesHelp')} topic={t('owes')} />}
      >
        <strong className="text-h2">{formatCop(summary.owesAmount)}</strong>
        <span className="text-caption text-muted-foreground">{owedText === '' ? t('owesNothing') : owedText}</span>
      </MetricCard>
      <MetricCard
        icon={<CalendarRange className="size-4" aria-hidden="true" />}
        label={t('year', { year: summary.year })}
      >
        <strong className="text-h2">{formatCop(summary.deliveredThisYear)}</strong>
        <span className="text-caption text-muted-foreground">{t('yearFoot')}</span>
      </MetricCard>
    </div>
  )
}

interface MetricCardProps {
  icon: ReactNode
  label: string
  help?: ReactNode
  children: ReactNode
}

function MetricCard({ icon, label, help, children }: MetricCardProps) {
  return (
    <section className="flex flex-col gap-2 rounded-2xl bg-card p-4 shadow-card">
      <div className="flex items-center gap-2 text-caption font-semibold text-muted-foreground">
        <span className="flex size-7 items-center justify-center rounded-full bg-primary-soft text-primary">
          {icon}
        </span>
        <span>{label}</span>
        {help}
      </div>
      {children}
    </section>
  )
}
