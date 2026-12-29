'use client'

import { Banknote, HandCoins, Scale, Wallet } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { DifferenceText } from '@/shared/components/Figures/DifferenceText'
import { MetricCard } from '@/shared/components/Figures/MetricCard'
import type { TrendMonth } from '@/shared/models/monthFigures'
import { formatCop } from '@/shared/utils/formatCop'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { shortenName } from '@/shared/utils/shortenName'
import { resultToneColours } from '../constants/resultToneColours'
import type { DashboardSummary } from '../models/dashboardSummary'
import { describeMonthResult } from '../utils/describeMonthResult'
import { Sparkline } from './Sparkline'

interface HomeMetricsProps {
  summary: DashboardSummary
  trend: TrendMonth[] | undefined
}

/** Entró · Salió · Resultado · Te deben (wireframe 03): each card says one short line under its figure (D-40). */
export function HomeMetrics({ summary, trend }: HomeMetricsProps) {
  const t = useTranslations('home.metrics')
  const tResult = useTranslations('home.resultWords')
  const previous = summary.previous
  const monthName = readMonthName(summary.year, summary.month)
  const previousMonthName = readPreviousMonthName(summary.year, summary.month)
  const receivedValues = (trend ?? []).map((trendMonth) => {
    return trendMonth.received
  })
  const spentValues = (trend ?? []).map((trendMonth) => {
    return trendMonth.spent
  })
  const result = describeMonthResult(summary.received, summary.spent, summary.result.kind)
  const mainDebtor = summary.mainDebtor

  return (
    <div className="grid grid-cols-1 gap-3 rounded-2xl bg-card p-3 shadow-card min-[420px]:grid-cols-2 xl:grid-cols-4">
      <MetricCard
        icon={Banknote}
        iconClassName="bg-success-soft text-success-text"
        label={t('received')}
        value={formatCop(summary.received)}
        aside={<Sparkline values={receivedValues} className="text-success" />}
        foot={
          previous === null ? (
            <span>
              {summary.received === 0 ? t('noReceived', { month: monthName }) : t('receivedIn', { month: monthName })}
            </span>
          ) : (
            <DifferenceText
              difference={previous.receivedDifference}
              isLessBetter={false}
              comparedMonth={previousMonthName}
            />
          )
        }
      />
      <MetricCard
        icon={Wallet}
        iconClassName="bg-primary-soft text-primary"
        label={t('spent')}
        value={formatCop(summary.spent)}
        aside={<Sparkline values={spentValues} className="text-primary" />}
        foot={
          previous === null ? (
            <span>{summary.spent === 0 ? t('noSpent', { month: monthName }) : t('spentIn', { month: monthName })}</span>
          ) : (
            <DifferenceText difference={previous.spentDifference} isLessBetter comparedMonth={previousMonthName} />
          )
        }
      />
      <MetricCard
        icon={Scale}
        iconClassName="bg-success-soft text-success-text"
        label={t('result')}
        help={t('resultHelp')}
        value={formatCop(summary.leftOver, { signed: true })}
        valueClassName={resultToneColours[result.tone]}
        foot={
          <span className={result.tone === 'neutral' ? undefined : resultToneColours[result.tone]}>
            {tResult(result.word)}
          </span>
        }
      />
      <MetricCard
        icon={HandCoins}
        iconClassName="bg-info-soft text-info-text"
        label={t('owedToYou')}
        help={t('owedToYouHelp')}
        value={formatCop(summary.owedToYou)}
        foot={
          <>
            <span className="truncate">
              {mainDebtor === null ? t('nobodyOwes') : shortenName(mainDebtor.personName)}
            </span>
            {summary.youOwe > 0 && (
              <span className="whitespace-nowrap">
                {t.rich('youOwe', {
                  amount: formatCop(summary.youOwe),
                  strong: (chunks) => {
                    return <strong className="text-foreground">{chunks}</strong>
                  },
                })}
              </span>
            )}
          </>
        }
      />
    </div>
  )
}

function readMonthName(year: number, month: number): string {
  const name = formatMonthYear(year, month).split(' ')[0]
  return name.toLowerCase()
}

function readPreviousMonthName(year: number, month: number): string {
  const previousMonth = month === 1 ? 12 : month - 1
  const previousYear = month === 1 ? year - 1 : year
  return readMonthName(previousYear, previousMonth)
}
