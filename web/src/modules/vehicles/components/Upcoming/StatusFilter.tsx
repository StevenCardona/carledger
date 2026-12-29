'use client'

import { ChevronDown, ListFilter } from 'lucide-react'
import { useTranslations } from 'next-intl'
import {
  DropdownMenu,
  DropdownMenuCheckboxItem,
  DropdownMenuContent,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Badge } from '@/shared/components/Badge'
import type { UpcomingStatusCounts, UpcomingStatusFilter } from '@/shared/models/upcomingList'
import { upcomingStatusColours } from '../../constants/upcomingStatusColours'
import { upcomingStatusOrder } from '../../utils/upcomingFilters'
import { StatusName } from './StatusName'

interface StatusFilterProps {
  statuses: UpcomingStatusFilter[]
  counts: UpcomingStatusCounts | undefined
  onToggle: (status: UpcomingStatusFilter) => void
}

/** Which statuses to show: a menu that stays open to turn on one or several (D-32: Vencido and Por vencer by default). */
export function StatusFilter({ statuses, counts, onToggle }: StatusFilterProps) {
  const t = useTranslations('upcoming.statuses')
  const countByStatus = {
    overdue: counts?.overdue,
    soon: counts?.dueSoon,
    ok: counts?.upToDate,
  }

  return (
    <DropdownMenu>
      <DropdownMenuTrigger className="group inline-flex min-h-11 shrink-0 items-center gap-2 rounded-lg border bg-card px-3 text-caption font-semibold transition-colors outline-none hover:border-primary focus-visible:ring-3 focus-visible:ring-ring/50 max-sm:w-full data-[state=open]:border-primary">
        <ListFilter className="size-4 text-muted-foreground" aria-hidden="true" />
        <span className="font-normal text-muted-foreground">{t('label')}</span>
        {statuses.map((status) => {
          return <StatusName key={status} status={status} />
        })}
        <ChevronDown
          className="ml-auto size-4 text-muted-foreground transition-transform group-data-[state=open]:rotate-180"
          aria-hidden="true"
        />
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="min-w-60">
        {upcomingStatusOrder.map((status) => {
          return (
            <DropdownMenuCheckboxItem
              key={status}
              checked={statuses.includes(status)}
              onCheckedChange={() => {
                onToggle(status)
              }}
              onSelect={(event) => {
                event.preventDefault()
              }}
              className="min-h-11 px-3 pr-10 text-body"
            >
              <StatusName status={status} />
              <Badge tone={upcomingStatusColours[status].badge} className="ml-auto min-w-7 px-2 tabular-nums">
                {countByStatus[status] ?? '–'}
              </Badge>
            </DropdownMenuCheckboxItem>
          )
        })}
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
