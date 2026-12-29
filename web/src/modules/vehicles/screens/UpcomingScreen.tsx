'use client'

import { CircleCheck } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { HelpTip } from '@/shared/components/HelpTip'
import { LoadingState } from '@/shared/components/LoadingState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useProfile } from '@/shared/hooks/useProfile'
import { defaultUpcomingStatuses, useUpcoming } from '@/shared/hooks/useUpcoming'
import type { UpcomingStatusFilter } from '@/shared/models/upcomingList'
import { StatusFilter } from '../components/Upcoming/StatusFilter'
import { UpcomingGroup } from '../components/Upcoming/UpcomingGroup'
import {
  countUpcomingKind,
  groupUpcomingByStatus,
  readUpcomingKinds,
  toggleUpcomingStatus,
  upcomingKindChips,
  type UpcomingKindChip,
} from '../utils/upcomingFilters'

/** Pendientes (D-42): what is overdue or due soon across every vehicle and driver, in one list by urgency. */
export function UpcomingScreen() {
  const t = useTranslations('upcoming')
  const apiErrorMessage = useApiErrorMessage()
  const [statuses, setStatuses] = useState<UpcomingStatusFilter[]>(defaultUpcomingStatuses)
  const [kindChip, setKindChip] = useState<UpcomingKindChip>('all')
  const upcomingQuery = useUpcoming(statuses, readUpcomingKinds(kindChip))
  const profileQuery = useProfile()
  const upcoming = upcomingQuery.data
  const alertLeadDays = profileQuery.data?.alertLeadDays ?? 15
  const kindOptions = upcomingKindChips.map((chip) => {
    const count = upcoming === undefined ? null : countUpcomingKind(chip, upcoming.byKind)
    const name = t(`kinds.${chip}`)
    return { value: chip, label: chip === 'all' || count === null ? name : `${name} (${count})` }
  })

  return (
    <div className="flex flex-col gap-4">
      <header>
        <h1 className="text-h1">
          {t('title')}
          {upcoming !== undefined && <span className="ml-2 text-muted-foreground">({upcoming.badge})</span>}
        </h1>
        <p className="mt-1 flex flex-wrap items-center gap-1 text-muted-foreground">
          {t('subtitle')}
          <HelpTip text={t('help', { days: alertLeadDays })} topic={t('statuses.soon')} />
        </p>
      </header>
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <span id="upcoming-kinds" className="sr-only">
          {t('kindsLabel')}
        </span>
        <ChoiceChips
          labelledBy="upcoming-kinds"
          value={kindChip}
          options={kindOptions}
          onChange={setKindChip}
          isOneLineOnPhone
        />
        <StatusFilter
          statuses={statuses}
          counts={upcoming?.byStatus}
          onToggle={(status) => {
            setStatuses(toggleUpcomingStatus(statuses, status))
          }}
        />
      </div>
      {upcomingQuery.isError && (
        <ErrorState
          message={apiErrorMessage(upcomingQuery.error)}
          onRetry={() => {
            void upcomingQuery.refetch()
          }}
        />
      )}
      {upcomingQuery.isPending && <LoadingState />}
      {upcoming !== undefined && upcoming.items.length === 0 && (
        <EmptyState icon={CircleCheck} title={t('empty.title')} description={t('empty.description')} />
      )}
      {upcoming !== undefined && upcoming.items.length > 0 && (
        <div className="flex flex-col gap-5">
          {groupUpcomingByStatus(upcoming.items).map((group) => {
            return <UpcomingGroup key={group.status} status={group.status} items={group.items} />
          })}
        </div>
      )}
    </div>
  )
}
