'use client'

import { useState } from 'react'
import { Skeleton } from '@/components/ui/skeleton'
import { FixedQuotaCard } from '@/shared/components/FixedQuotaCard/FixedQuotaCard'
import { useQuotaPeriods } from '@/shared/hooks/useQuotaPeriods'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { readToday } from '@/shared/utils/readToday'
import type { PersonSummary } from '../models/personSummary'
import { PersonActivity } from './PersonActivity'
import { PersonDeliveries } from './PersonDeliveries'
import { PersonMetrics } from './PersonMetrics'

interface PersonQuotaSectionProps {
  summary: PersonSummary | undefined
  firstName: string
}

/** The money part of a person's page (wireframe 07b), shown when they have a fixed quota. */
export function PersonQuotaSection({ summary, firstName }: PersonQuotaSectionProps) {
  if (summary === undefined) {
    return <Skeleton className="h-32 rounded-2xl" />
  }
  const mainQuota = summary.quotas.find((quota) => {
    return quota.direction === 'Incoming' && quota.status !== 'Ended'
  })
  return (
    <div className="flex flex-col gap-4">
      <PersonMetrics summary={summary} />
      {mainQuota !== undefined && <MainQuotaDetails quota={mainQuota} summary={summary} firstName={firstName} />}
    </div>
  )
}

interface MainQuotaDetailsProps {
  quota: FixedQuota
  summary: PersonSummary
  firstName: string
}

function MainQuotaDetails({ quota, summary, firstName }: MainQuotaDetailsProps) {
  const [today] = useState(readToday)
  const monthStart = `${summary.year}-${String(summary.month).padStart(2, '0')}-01`
  const periodsQuery = useQuotaPeriods(quota.id, monthStart)
  const monthName = formatMonthYear(summary.year, summary.month).split(' ')[0].toLowerCase()

  return (
    <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
      <div className="flex flex-col gap-4">
        <PersonDeliveries periods={periodsQuery.data} monthName={monthName} today={today} />
        <PersonActivity firstName={firstName} periods={periodsQuery.data} />
      </div>
      <aside className="flex flex-col gap-4">
        {summary.quotas.map((personQuota) => {
          return <FixedQuotaCard key={personQuota.id} quota={personQuota} today={today} showsPlate />
        })}
      </aside>
    </div>
  )
}
