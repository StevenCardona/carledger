'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { formatCop } from '@/shared/utils/formatCop'
import { formatMonthYear, formatShortMonth } from '@/shared/utils/formatMonthYear'
import type { TrendMonth } from '@/shared/models/monthFigures'
import { scaleTrendBars } from '@/shared/utils/scaleTrendBars'

interface IncomeExpenseChartProps {
  trend: TrendMonth[]
}

/** "Lo que entra y lo que sale": income and expense columns per month, the current one last and bold. */
export function IncomeExpenseChart({ trend }: IncomeExpenseChartProps) {
  const t = useTranslations('vehicleDetail.summary')
  const bars = scaleTrendBars(trend)
  const currentMonth = trend.at(-1)
  const hasMovements = trend.some((trendMonth) => {
    return trendMonth.received > 0 || trendMonth.spent > 0
  })

  if (currentMonth === undefined || !hasMovements) {
    return <p className="py-6 text-center text-caption text-muted-foreground">{t('chartEmpty')}</p>
  }

  const chartLabel = t('chartLabel', {
    month: formatMonthYear(currentMonth.year, currentMonth.month),
    received: formatCop(currentMonth.received),
    spent: formatCop(currentMonth.spent),
  })

  return (
    <div role="img" aria-label={chartLabel} className="flex h-48 items-end gap-2 sm:gap-4">
      {bars.map((bar, barIndex) => {
        const isCurrent = barIndex === bars.length - 1
        return (
          <div
            key={`${bar.year}-${bar.month}`}
            className="flex h-full flex-1 flex-col items-center justify-end gap-1.5"
          >
            <div className="flex w-full flex-1 items-end justify-center gap-0.5">
              <span
                className="w-full max-w-[22px] rounded-t bg-brand-secondary"
                style={{ height: `${bar.receivedHeight}%` }}
                title={`${t('income')} ${formatCop(bar.received)}`}
              />
              <span
                className="w-full max-w-[22px] rounded-t bg-primary"
                style={{ height: `${bar.spentHeight}%` }}
                title={`${t('expenses')} ${formatCop(bar.spent)}`}
              />
            </div>
            <span className={cn('text-caption text-muted-foreground', isCurrent && 'font-bold text-foreground')}>
              {formatShortMonth(bar.year, bar.month)}
            </span>
          </div>
        )
      })}
    </div>
  )
}
