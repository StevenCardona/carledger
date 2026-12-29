'use client'

import { ArrowRight } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { formatMonthName } from '@/shared/utils/formatMonthName'
import { lastMovementsCount } from '../../constants/historyPageSize'
import { useVehicleHistory } from '../../hooks/vehicleDetail/useVehicleHistory'
import { useVehicleTrend } from '../../hooks/vehicleDetail/useVehicleTrend'
import type { VehicleDetail } from '../../models/vehicleDetail'
import type { VehicleSummary } from '../../models/vehicleSummary'
import { findMissingFacts } from '../../utils/findMissingFacts'
import { ChartLegend } from '@/shared/components/Figures/ChartLegend'
import { CompleteProfileCard } from './CompleteProfileCard'
import { IncomeExpenseChart } from '@/shared/components/Figures/IncomeExpenseChart'
import { MovementRow } from './MovementRow'
import { DriversCard } from './DriversCard'
import { OwnershipUsageCard } from './OwnershipUsageCard'
import { PendingCard } from './PendingCard'

interface SummaryTabProps {
  vehicle: VehicleDetail
  summary: VehicleSummary | undefined
  onShowHistory: () => void
  onEdit: () => void
}

/** Resumen (wireframe 06): the chart and last movements, with pending items and costs on the rail. */
export function SummaryTab({ vehicle, summary, onShowHistory, onEdit }: SummaryTabProps) {
  const t = useTranslations('vehicleDetail.summary')
  const trendQuery = useVehicleTrend(vehicle.id)
  const historyQuery = useVehicleHistory(vehicle.id, 'All', lastMovementsCount)
  const lastMovements = historyQuery.data?.pages[0].items ?? []
  const monthName = summary === undefined ? '' : formatMonthName(summary.year, summary.month)

  return (
    <div>
      <div className="mb-3">
        <h2 className="text-h3">{t('title', { month: monthName })}</h2>
        <span className="text-caption text-muted-foreground">{t('subtitle')}</span>
      </div>
      <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex flex-col gap-4">
          <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
            <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
              <h3 className="text-h3">{t('chartTitle')}</h3>
              <ChartLegend />
            </div>
            {trendQuery.data === undefined && <Skeleton className="h-48" />}
            {trendQuery.data !== undefined && <IncomeExpenseChart trend={trendQuery.data} />}
          </section>
          <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
            <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
              <h3 className="text-h3">{t('lastMovements')}</h3>
              <Button type="button" variant="link" className="px-0" onClick={onShowHistory}>
                {t('seeHistory')}
                <ArrowRight aria-hidden="true" />
              </Button>
            </div>
            {historyQuery.isPending && <Skeleton className="h-32" />}
            {!historyQuery.isPending && lastMovements.length === 0 && (
              <p className="text-caption text-muted-foreground">{t('noMovements')}</p>
            )}
            <ul>
              {lastMovements.map((item) => {
                return <MovementRow key={`${item.kind}-${item.id}`} item={item} showsKm={false} />
              })}
            </ul>
          </section>
        </div>
        <aside className="flex flex-col gap-4 lg:sticky lg:top-4">
          {summary === undefined && <Skeleton className="h-40 rounded-2xl" />}
          {summary !== undefined && (
            <>
              <PendingCard items={summary.upcoming} />
              <OwnershipUsageCard
                ownershipMonthlyCost={summary.ownershipMonthlyCost}
                usageMonthlyCost={summary.usageMonthlyCost}
                monthlyLegalCost={vehicle.monthlyLegalCost}
              />
            </>
          )}
          <DriversCard vehicle={vehicle} />
          <CompleteProfileCard missingFacts={findMissingFacts(vehicle)} onAdd={onEdit} />
        </aside>
      </div>
    </div>
  )
}
