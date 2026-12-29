'use client'

import { ChevronDown, ListFilter } from 'lucide-react'
import { useTranslations } from 'next-intl'
import {
  DropdownMenu,
  DropdownMenuCheckboxItem,
  DropdownMenuContent,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { cn } from '@/lib/utils'
import type { UpcomingStatusCounts, UpcomingStatusFilter } from '@/shared/models/upcomingList'
import { upcomingStatusColours } from '../../constants/upcomingStatusColours'
import { upcomingStatusOrder } from '../../utils/upcomingFilters'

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
              <span
                className={cn(
                  'ml-auto min-w-7 rounded-full px-2 py-0.5 text-center text-caption font-semibold tabular-nums',
                  upcomingStatusColours[status].badge,
                )}
              >
                {countByStatus[status] ?? '–'}
              </span>
            </DropdownMenuCheckboxItem>
          )
        })}
      </DropdownMenuContent>
    </DropdownMenu>
  )
}

interface StatusNameProps {
  status: UpcomingStatusFilter
}

/** The dot and the name in the colour of the status, as in the headings of the list. */
function StatusName({ status }: StatusNameProps) {
  const t = useTranslations('upcoming.statuses')
  const colours = upcomingStatusColours[status]

  return (
    <span className={cn('inline-flex items-center gap-1.5 font-semibold whitespace-nowrap', colours.text)}>
      <span className={cn('size-2.5 rounded-full', colours.dot)} aria-hidden="true" />
      {t(status)}
    </span>
  )
}
