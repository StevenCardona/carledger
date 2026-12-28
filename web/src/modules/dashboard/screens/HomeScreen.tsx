'use client'

import { CarFront, Plus } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState, type ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { ChartLegend } from '@/shared/components/Figures/ChartLegend'
import { IncomeExpenseChart } from '@/shared/components/Figures/IncomeExpenseChart'
import { SpendingDonut } from '@/shared/components/Figures/SpendingDonut'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useProfile } from '@/shared/hooks/useProfile'
import { defaultUpcomingStatuses, useUpcoming } from '@/shared/hooks/useUpcoming'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { readToday } from '@/shared/utils/readToday'
import { ForecastCard } from '../components/ForecastCard'
import { HomeHero } from '../components/HomeHero'
import { HomeMetrics } from '../components/HomeMetrics'
import { HomePendingCard } from '../components/HomePendingCard'
import { TipAlert } from '../components/TipAlert'
import { VehicleRanking } from '../components/VehicleRanking'
import { WeekDeliveries } from '../components/WeekDeliveries'
import { useDashboardSummary } from '../hooks/useDashboardSummary'
import { useDashboardTrend } from '../hooks/useDashboardTrend'
import { useQuotaWeek } from '../hooks/useQuotaWeek'
import { useTip } from '../hooks/useTip'
import { readMonthOptions } from '../utils/readMonthOptions'

interface HomeScreenProps {
  /** "Registrar algo": the global quick add, given by the route (it lives in the vehicles module). */
  registerAction: ReactNode
}

/** Inicio (wireframe 03): how the month goes for every vehicle, who owes you, what you owe and what is pending. */
export function HomeScreen({ registerAction }: HomeScreenProps) {
  const t = useTranslations('home')
  const apiErrorMessage = useApiErrorMessage()
  const [monthOptions] = useState(() => {
    return readMonthOptions(readToday())
  })
  const [month, setMonth] = useState(monthOptions[0].value)
  const summaryQuery = useDashboardSummary(month)
  const trendQuery = useDashboardTrend()
  const quotaWeekQuery = useQuotaWeek()
  const tipQuery = useTip()
  const profileQuery = useProfile()
  const upcomingQuery = useUpcoming(defaultUpcomingStatuses, [])
  const summary = summaryQuery.data
  const firstName = (profileQuery.data?.fullName ?? '').split(' ')[0]
  const monthName = summary === undefined ? '' : formatMonthYear(summary.year, summary.month).split(' ')[0]
  const tip = tipQuery.data ?? null
  const weekQuotas = quotaWeekQuery.data?.quotas ?? []

  const hero = (
    <HomeHero
      firstName={firstName}
      summary={summary}
      pendingCount={upcomingQuery.data?.badge}
      month={month}
      monthOptions={monthOptions}
      onMonthChange={setMonth}
      registerAction={registerAction}
    />
  )

  if (summaryQuery.isError) {
    return (
      <div className="flex flex-col gap-4">
        {hero}
        <ErrorState
          message={apiErrorMessage(summaryQuery.error)}
          onRetry={() => {
            void summaryQuery.refetch()
          }}
        />
      </div>
    )
  }

  if (summary === undefined) {
    return (
      <div className="flex flex-col gap-4">
        {hero}
        <Skeleton className="h-36 rounded-2xl" />
        <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
          <Skeleton className="h-80 rounded-2xl" />
          <Skeleton className="h-80 rounded-2xl" />
        </div>
      </div>
    )
  }

  if (summary.vehicles.length === 0) {
    return (
      <div className="flex flex-col gap-4">
        {hero}
        <EmptyState
          icon={CarFront}
          title={t('empty.title')}
          description={t('empty.description')}
          action={
            <Button asChild>
              <Link href="/vehicles/new">
                <Plus aria-hidden="true" />
                {t('empty.action')}
              </Link>
            </Button>
          }
        />
      </div>
    )
  }

  return (
    <div className="flex flex-col gap-4">
      {hero}
      <HomeMetrics summary={summary} trend={trendQuery.data} />
      {tip !== null && <TipAlert tip={tip} />}
      <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex min-w-0 flex-col gap-4">
          <VehicleRanking vehicles={summary.vehicles} monthName={monthName.toLowerCase()} />
          <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
            <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
              <h2 className="text-h3">{t('trendTitle')}</h2>
              <ChartLegend />
            </div>
            {trendQuery.isPending && <Skeleton className="h-48" />}
            {trendQuery.data === undefined && trendQuery.isError && (
              <ErrorState
                onRetry={() => {
                  void trendQuery.refetch()
                }}
              />
            )}
            {trendQuery.data !== undefined && <IncomeExpenseChart trend={trendQuery.data} />}
          </section>
          {weekQuotas.length > 0 && <WeekDeliveries quotas={weekQuotas} />}
        </div>
        <aside className="flex min-w-0 flex-col gap-4">
          <HomePendingCard />
          <section className="rounded-2xl bg-card p-4 shadow-card">
            <div className="mb-3 flex items-center justify-between gap-2">
              <h2 className="text-h3">{t('spendingTitle')}</h2>
              <span className="text-caption text-muted-foreground">{monthName}</span>
            </div>
            <SpendingDonut monthName={monthName.toLowerCase()} byCategory={summary.byCategory} />
          </section>
          <ForecastCard />
        </aside>
      </div>
    </div>
  )
}
