'use client'

import { useState } from 'react'
import { ErrorState } from '@/shared/components/ErrorState'
import { QuotaEntryDialog } from '@/shared/components/FixedQuotaCard/QuotaEntryDialog'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useQuotaPeriods } from '@/shared/hooks/useQuotaPeriods'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaPeriod } from '@/shared/models/quotaPeriods'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { readToday } from '@/shared/utils/readToday'
import type { PersonSummary } from '../models/personSummary'
import { PersonActivity } from './PersonActivity'
import { PersonDeliveries } from './PersonDeliveries'

interface PersonQuotaSectionProps {
  summary: PersonSummary
  firstName: string
}

/** What the person delivers (D-43): one card of deliveries per quota they pay, where each day is recorded. */
export function PersonQuotaSection({ summary, firstName }: PersonQuotaSectionProps) {
  const monthStart = `${summary.year}-${String(summary.month).padStart(2, '0')}-01`
  const monthName = formatMonthYear(summary.year, summary.month).split(' ')[0].toLowerCase()
  const shownQuotas = summary.quotas.filter((quota) => {
    return quota.direction === 'Incoming' && (quota.status !== 'Ended' || quota.balance > 0)
  })
  if (shownQuotas.length === 0) {
    return null
  }

  return (
    <>
      {shownQuotas.map((quota) => {
        return (
          <QuotaDeliveries
            key={quota.id}
            quota={quota}
            monthStart={monthStart}
            monthName={monthName}
            showsPlate={shownQuotas.length > 1}
          />
        )
      })}
      <QuotaActivity quota={shownQuotas[0]} monthStart={monthStart} firstName={firstName} />
    </>
  )
}

interface QuotaDeliveriesProps {
  quota: FixedQuota
  monthStart: string
  monthName: string
  showsPlate: boolean
}

function QuotaDeliveries({ quota, monthStart, monthName, showsPlate }: QuotaDeliveriesProps) {
  const apiErrorMessage = useApiErrorMessage()
  const [today] = useState(readToday)
  const [openEntry, setOpenEntry] = useState<{ period?: QuotaPeriod } | null>(null)
  const periodsQuery = useQuotaPeriods(quota.id, monthStart)

  if (periodsQuery.data === undefined && periodsQuery.isError) {
    return (
      <ErrorState
        message={apiErrorMessage(periodsQuery.error)}
        onRetry={() => {
          void periodsQuery.refetch()
        }}
      />
    )
  }
  return (
    <>
      <PersonDeliveries
        quota={quota}
        periods={periodsQuery.data}
        monthName={monthName}
        today={today}
        showsPlate={showsPlate}
        onRegister={() => {
          setOpenEntry({})
        }}
        onSelectDay={(period) => {
          setOpenEntry({ period })
        }}
      />
      {openEntry !== null && (
        <QuotaEntryDialog
          quota={quota}
          period={openEntry.period}
          onClose={() => {
            setOpenEntry(null)
          }}
        />
      )}
    </>
  )
}

interface QuotaActivityProps {
  quota: FixedQuota
  monthStart: string
  firstName: string
}

function QuotaActivity({ quota, monthStart, firstName }: QuotaActivityProps) {
  const periodsQuery = useQuotaPeriods(quota.id, monthStart)

  // The card of deliveries, which reads the same, already offers to load again.
  if (periodsQuery.data === undefined && periodsQuery.isError) {
    return null
  }
  return <PersonActivity firstName={firstName} periods={periodsQuery.data} />
}
