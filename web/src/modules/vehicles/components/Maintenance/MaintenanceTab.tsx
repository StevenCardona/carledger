'use client'

import { Plus, Scale, Wrench } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { HelpTip } from '@/shared/components/HelpTip'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { formatCop } from '@/shared/utils/formatCop'
import { readToday } from '@/shared/utils/readToday'
import { useMaintenancePlan } from '../../hooks/maintenance/useMaintenancePlan'
import { useWorkshopComparisons } from '../../hooks/maintenance/useWorkshopComparisons'
import { useVehicleHistory } from '../../hooks/vehicleDetail/useVehicleHistory'
import type { MaintenancePlanItem } from '../../models/maintenance'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { summarizeMaintenance } from '../../utils/summarizeMaintenance'
import { MovementRow } from '../VehicleDetail/MovementRow'
import { MaintenanceDialog } from './MaintenanceDialog'
import { PlanItemDialog } from './PlanItemDialog'
import { PlanItemRow } from './PlanItemRow'

interface MaintenanceTabProps {
  vehicle: VehicleDetail
}

const recentCount = 5
const historyPageSize = 50

/** Mantenimiento (wireframe 06): the plan, the last repairs, key facts and the workshop comparison. */
export function MaintenanceTab({ vehicle }: MaintenanceTabProps) {
  const t = useTranslations('maintenance')
  const apiErrorMessage = useApiErrorMessage()
  const planQuery = useMaintenancePlan(vehicle.id)
  const comparisonsQuery = useWorkshopComparisons(vehicle.id)
  const historyQuery = useVehicleHistory(vehicle.id, 'Maintenance', historyPageSize)
  const [today] = useState(readToday)
  const [isRecordOpen, setIsRecordOpen] = useState(false)
  const [adjustedItem, setAdjustedItem] = useState<MaintenancePlanItem | null>(null)
  const year = Number(today.slice(0, 4))
  const historyItems = (historyQuery.data?.pages ?? []).flatMap((page) => {
    return page.items
  })
  const facts = summarizeMaintenance(historyItems, year)
  const activeItems = (planQuery.data?.items ?? []).filter((item) => {
    return item.isActive
  })
  const inactiveItems = (planQuery.data?.items ?? []).filter((item) => {
    return !item.isActive
  })

  return (
    <div className="flex flex-col gap-4">
      <div className="flex flex-wrap items-center justify-between gap-2">
        <div>
          <h2 className="text-h3">{t('title')}</h2>
          <span className="text-caption text-muted-foreground">
            {planQuery.data?.kmPerDay === null ? t('subtitleNoUsage') : t('subtitle')}
          </span>
        </div>
        <Button
          type="button"
          onClick={() => {
            setIsRecordOpen(true)
          }}
        >
          <Plus aria-hidden="true" />
          {t('record.open')}
        </Button>
      </div>
      <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
          <h3 className="mb-1 flex items-center gap-1 text-h3">
            {t('plan.title')}
            <HelpTip text={t('plan.help')} topic={t('plan.title')} />
          </h3>
          {planQuery.data !== undefined && (
            <p className="mb-2 text-caption text-muted-foreground">{planQuery.data.note}</p>
          )}
          {planQuery.isPending && <Skeleton className="h-48" />}
          {planQuery.isError && (
            <ErrorState
              message={apiErrorMessage(planQuery.error)}
              onRetry={() => {
                void planQuery.refetch()
              }}
            />
          )}
          {activeItems.map((item) => {
            return (
              <PlanItemRow
                key={item.maintenanceTypeId}
                item={item}
                onAdjust={() => {
                  setAdjustedItem(item)
                }}
              />
            )
          })}
          {inactiveItems.length > 0 && (
            <details className="mt-2">
              <summary className="cursor-pointer text-caption font-semibold text-primary">
                {t('plan.inactive', { count: inactiveItems.length })}
              </summary>
              {inactiveItems.map((item) => {
                return (
                  <PlanItemRow
                    key={item.maintenanceTypeId}
                    item={item}
                    onAdjust={() => {
                      setAdjustedItem(item)
                    }}
                  />
                )
              })}
            </details>
          )}
          <div className="mt-4 flex items-baseline justify-between border-b pb-1 text-caption font-semibold text-muted-foreground">
            <span>{t('recent.title')}</span>
            <span>{t('recent.year', { amount: formatCop(facts.spentThisYear), year })}</span>
          </div>
          {historyQuery.isPending && <Skeleton className="mt-2 h-24" />}
          {historyQuery.isSuccess && historyItems.length === 0 && (
            <EmptyState icon={Wrench} title={t('recent.emptyTitle')} description={t('recent.emptyDescription')} />
          )}
          {historyItems.slice(0, recentCount).map((item) => {
            return <MovementRow key={`${item.kind}-${item.id}`} item={item} showsKm />
          })}
        </section>
        <aside className="flex flex-col gap-4 lg:sticky lg:top-4">
          <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
            <h3 className="mb-2 text-h3">{t('facts.title')}</h3>
            <div className="flex flex-col gap-3">
              <div>
                <span className="block text-caption text-muted-foreground">{t('facts.spent')}</span>
                <strong>{formatCop(facts.spentThisYear)}</strong>
              </div>
              <div>
                <span className="block text-caption text-muted-foreground">{t('facts.trusted')}</span>
                <strong>
                  {facts.trustedWorkshop === null
                    ? t('facts.noWorkshop')
                    : t('facts.visits', { name: facts.trustedWorkshop.name, count: facts.trustedWorkshop.visits })}
                </strong>
              </div>
            </div>
          </section>
          {(comparisonsQuery.data ?? []).map((comparison) => {
            return (
              <section
                key={comparison.maintenanceTypeId}
                className="flex gap-3 rounded-2xl bg-info-soft p-4 text-info-text"
              >
                <Scale className="size-5 shrink-0" aria-hidden="true" />
                <div>
                  <strong className="block">{t('comparison.title')}</strong>
                  <p className="text-caption">
                    {t('comparison.message', {
                      type: comparison.name.toLowerCase(),
                      expensive: comparison.expensiveWorkshopName,
                      difference: formatCop(comparison.difference),
                      cheap: comparison.cheapWorkshopName,
                    })}
                  </p>
                </div>
              </section>
            )
          })}
        </aside>
      </div>
      {isRecordOpen && (
        <MaintenanceDialog
          vehicle={vehicle}
          initialTypeId={null}
          onClose={() => {
            setIsRecordOpen(false)
          }}
        />
      )}
      {adjustedItem !== null && (
        <PlanItemDialog
          vehicleId={vehicle.id}
          item={adjustedItem}
          onClose={() => {
            setAdjustedItem(null)
          }}
        />
      )}
    </div>
  )
}
