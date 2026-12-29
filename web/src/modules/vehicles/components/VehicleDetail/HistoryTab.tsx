'use client'

import { Plus } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { ChoiceChips, type ChoiceChipOption } from '@/shared/components/ChoiceChips'
import { ErrorState } from '@/shared/components/ErrorState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { formatCop } from '@/shared/utils/formatCop'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { formatMonthName } from '@/shared/utils/formatMonthName'
import { historyPageSize } from '../../constants/historyPageSize'
import { useVehicleHistory } from '../../hooks/vehicleDetail/useVehicleHistory'
import type { HistoryFilter } from '../../models/vehicleHistory'
import type { VehicleDetail } from '../../models/vehicleDetail'
import type { VehicleSummary } from '../../models/vehicleSummary'
import { groupHistoryByMonth } from '../../utils/groupHistoryByMonth'
import { AddMovementMenu } from '../Capture/AddMovementMenu'
import { MovementRow } from './MovementRow'
import { SpendingDonut } from '@/shared/components/Figures/SpendingDonut'

interface HistoryTabProps {
  vehicle: VehicleDetail
  summary: VehicleSummary | undefined
}

const historyFilters: HistoryFilter[] = ['All', 'Fuel', 'Maintenance', 'Documents', 'Income']

/** Historial (wireframe 06): every movement, month by month, filtered by type in the server. */
export function HistoryTab({ vehicle, summary }: HistoryTabProps) {
  const t = useTranslations('vehicleDetail.history')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const [filter, setFilter] = useState<HistoryFilter>('All')
  const historyQuery = useVehicleHistory(vehicle.id, filter, historyPageSize)
  const filterOptions: ChoiceChipOption<HistoryFilter>[] = historyFilters.map((historyFilter) => {
    return { value: historyFilter, label: t(`filters.${historyFilter}`) }
  })
  const items = historyQuery.data?.pages.flatMap((page) => {
    return page.items
  })
  const months = historyQuery.data?.pages.flatMap((page) => {
    return page.months
  })
  const groups = groupHistoryByMonth(items ?? [], months ?? [])
  const monthName = summary === undefined ? '' : formatMonthName(summary.year, summary.month)

  return (
    <div>
      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
        <div>
          <h2 className="text-h3">{t('title')}</h2>
          <span className="text-caption text-muted-foreground">{t('subtitle')}</span>
        </div>
        <AddMovementMenu vehicle={vehicle} />
      </div>
      <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
          <span id="history-filter" className="sr-only">
            {t('filterLabel')}
          </span>
          <div className="mb-4">
            <ChoiceChips labelledBy="history-filter" value={filter} options={filterOptions} onChange={setFilter} />
          </div>
          {historyQuery.isPending && <Skeleton className="h-64" />}
          {historyQuery.isError && (
            <ErrorState
              message={apiErrorMessage(historyQuery.error)}
              onRetry={() => {
                void historyQuery.refetch()
              }}
            />
          )}
          {groups.length === 0 && historyQuery.isSuccess && (
            <p className="py-6 text-center text-caption text-muted-foreground">{t('empty')}</p>
          )}
          {groups.map((group) => {
            return (
              <div key={`${group.year}-${group.month}`} className="mt-5 first:mt-0">
                <div className="mb-2 flex flex-wrap justify-between gap-2 border-b pb-2 text-caption font-semibold text-muted-foreground">
                  <span>{formatMonthYear(group.year, group.month)}</span>
                  <span>
                    {t('monthTotals', { received: formatCop(group.received), spent: formatCop(group.spent) })}
                  </span>
                </div>
                <ul>
                  {group.items.map((item) => {
                    return <MovementRow key={`${item.kind}-${item.id}`} item={item} showsKm />
                  })}
                </ul>
              </div>
            )
          })}
          {historyQuery.hasNextPage && (
            <div className="mt-4 flex justify-center">
              <Button
                variant="outline"
                isLoading={historyQuery.isFetchingNextPage}
                loadingLabel={tCommon('loading')}
                onClick={() => {
                  void historyQuery.fetchNextPage()
                }}
              >
                <Plus aria-hidden="true" />
                {t('loadMore')}
              </Button>
            </div>
          )}
        </section>
        <aside className="flex flex-col gap-4 lg:sticky lg:top-4">
          {summary !== undefined && (
            <>
              <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
                <div className="mb-3 flex items-center justify-between gap-2">
                  <h3 className="text-h3">{t('whereTitle')}</h3>
                  <span className="text-caption text-muted-foreground capitalize">{monthName}</span>
                </div>
                <SpendingDonut monthName={monthName} byCategory={summary.byCategory} />
              </section>
              <section className="flex flex-col gap-2 rounded-2xl bg-card p-4 shadow-card sm:p-5">
                <div className="flex justify-between gap-2">
                  <span className="text-muted-foreground">{t('received')}</span>
                  <strong className="text-success-text tabular-nums">
                    {formatCop(summary.received, { signed: true })}
                  </strong>
                </div>
                <div className="flex justify-between gap-2">
                  <span className="text-muted-foreground">{t('spent')}</span>
                  <strong className="text-destructive-text tabular-nums">{formatCop(summary.spent)}</strong>
                </div>
                <div className="flex justify-between gap-2 border-t pt-2">
                  <strong>
                    {summary.leftOver >= 0 ? t('leftOver', { month: monthName }) : t('shortfall', { month: monthName })}
                  </strong>
                  <strong
                    className={
                      summary.leftOver >= 0 ? 'text-success-text tabular-nums' : 'text-destructive-text tabular-nums'
                    }
                  >
                    {formatCop(summary.leftOver, { signed: true })}
                  </strong>
                </div>
              </section>
            </>
          )}
        </aside>
      </div>
    </div>
  )
}
