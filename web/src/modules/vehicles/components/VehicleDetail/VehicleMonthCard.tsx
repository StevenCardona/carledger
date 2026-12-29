'use client'

import { Banknote, Fuel, Gauge, Route, Wallet } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { formatCop } from '@/shared/utils/formatCop'
import { formatKm } from '@/shared/utils/formatKm'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { FuelType } from '../../models/cardReading'
import type { VehicleSummary } from '../../models/vehicleSummary'
import { DifferenceText } from '@/shared/components/Figures/DifferenceText'
import { MetricCard } from '@/shared/components/Figures/MetricCard'

interface VehicleMonthCardProps {
  summary: VehicleSummary | undefined
  fuel: FuelType
}

const kmPerUnitFormat = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 1 })

/** This month's mini dashboard next to the photos (wireframe 06 §2), wired to BC-12. */
export function VehicleMonthCard({ summary, fuel }: VehicleMonthCardProps) {
  const t = useTranslations('vehicleDetail.month')

  if (summary === undefined) {
    return <Skeleton className="min-h-80 rounded-2xl" />
  }

  const previousMonthName = readPreviousMonthName(summary.year, summary.month)
  const previous = summary.previous

  return (
    <section className="flex flex-col gap-3 rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <h2 className="text-h3">{formatMonthYear(summary.year, summary.month)}</h2>
        {previous !== null && (
          <span className="text-caption text-muted-foreground">{t('compared', { month: previousMonthName })}</span>
        )}
      </div>
      <div className="grid grid-cols-1 gap-3 min-[420px]:grid-cols-2">
        <MetricCard
          icon={Wallet}
          iconClassName="bg-primary-soft text-primary"
          label={t('spent')}
          value={formatCop(summary.spent)}
          foot={
            previous === null ? (
              <span>{t('spentFoot')}</span>
            ) : (
              <DifferenceText difference={previous.spentDifference} isLessBetter />
            )
          }
        />
        <ResultMetric summary={summary} />
        <MetricCard
          icon={Fuel}
          iconClassName="bg-warning-soft text-warning-text"
          label={t('kmPerUnitLabel')}
          help={t('kmPerUnitHelp')}
          value={summary.kmPerUnit === null ? t('noData') : kmPerUnitFormat.format(summary.kmPerUnit)}
          unit={summary.kmPerUnit === null ? undefined : readKmPerUnitUnit(fuel, t)}
          foot={<span>{summary.kmPerUnit === null ? t('kmPerUnitEmpty') : t('lastFullTank')}</span>}
        />
        <MetricCard
          icon={Gauge}
          iconClassName="bg-muted text-muted-foreground"
          label={t('costPerKm')}
          help={t('costPerKmHelp')}
          value={summary.costPerKm === null ? t('noData') : formatCop(summary.costPerKm)}
          unit={summary.costPerKm === null ? undefined : t('costPerKmUnit')}
          foot={<span>{summary.costPerKm === null ? t('costPerKmEmpty') : t('costPerKmFoot')}</span>}
        />
      </div>
    </section>
  )
}

interface ResultMetricProps {
  summary: VehicleSummary
}

/** Profit, loss or net cost by the vehicle's use; personal use without income shows the month's km instead. */
function ResultMetric({ summary }: ResultMetricProps) {
  const t = useTranslations('vehicleDetail.month')
  const kind = summary.result.kind

  if (kind === 'None') {
    return (
      <MetricCard
        icon={Route}
        iconClassName="bg-info-soft text-info-text"
        label={t('monthKm')}
        value={summary.monthKm === null ? t('noData') : formatKm(summary.monthKm)}
        foot={<span>{t('monthKmFoot')}</span>}
      />
    )
  }
  const labels = { Profit: t('profit'), Loss: t('loss'), NetCost: t('netCost') }
  const isPositive = summary.leftOver >= 0
  return (
    <MetricCard
      icon={Banknote}
      iconClassName="bg-success-soft text-success-text"
      label={labels[kind]}
      value={formatCop(summary.leftOver, { signed: true })}
      valueClassName={isPositive ? 'text-success-text' : 'text-destructive-text'}
      foot={
        summary.previous === null ? (
          <span>{t('resultFoot')}</span>
        ) : (
          <DifferenceText difference={summary.previous.leftOverDifference} isLessBetter={false} />
        )
      }
    />
  )
}

function readKmPerUnitUnit(fuel: FuelType, t: ReturnType<typeof useTranslations<'vehicleDetail.month'>>): string {
  if (fuel === 'NaturalGas') {
    return t('kmPerUnitUnitCubicMeter')
  }
  if (fuel === 'Electric') {
    return t('kmPerUnitUnitKilowattHour')
  }
  return t('kmPerUnitUnit')
}

function readPreviousMonthName(year: number, month: number): string {
  const previousMonth = month === 1 ? 12 : month - 1
  const previousYear = month === 1 ? year - 1 : year
  const name = formatMonthYear(previousYear, previousMonth).split(' ')[0]
  return name.toLowerCase()
}
