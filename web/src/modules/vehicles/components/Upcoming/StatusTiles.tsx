'use client'

import { CircleAlert, CircleCheck, Clock, type LucideIcon } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import type { UpcomingStatusCounts, UpcomingStatusFilter } from '@/shared/models/upcomingList'

interface StatusTilesProps {
  statuses: UpcomingStatusFilter[]
  counts: UpcomingStatusCounts | undefined
  onToggle: (status: UpcomingStatusFilter) => void
}

const tiles: { status: UpcomingStatusFilter; icon: LucideIcon; iconClassName: string; countClassName: string }[] = [
  {
    status: 'overdue',
    icon: CircleAlert,
    iconClassName: 'bg-destructive-soft text-destructive-text',
    countClassName: 'text-destructive-text',
  },
  { status: 'soon', icon: Clock, iconClassName: 'bg-warning-soft text-warning-text', countClassName: '' },
  { status: 'ok', icon: CircleCheck, iconClassName: 'bg-success-soft text-success-text', countClassName: '' },
]

/** Vencido · Por vencer · Al día: each one turns on or off (D-32: the first two on by default). */
export function StatusTiles({ statuses, counts, onToggle }: StatusTilesProps) {
  const t = useTranslations('upcoming.statuses')
  const countByStatus = {
    overdue: counts?.overdue,
    soon: counts?.dueSoon,
    ok: counts?.upToDate,
  }

  return (
    <div role="group" aria-label={t('label')} className="grid grid-cols-3 gap-2 sm:gap-3">
      {tiles.map((tile) => {
        const isOn = statuses.includes(tile.status)
        const Icon = tile.icon
        return (
          <button
            key={tile.status}
            type="button"
            aria-pressed={isOn}
            onClick={() => {
              onToggle(tile.status)
            }}
            className={cn(
              'flex min-w-0 items-center gap-3 rounded-2xl border-2 bg-card p-3 text-left shadow-card transition-colors outline-none focus-visible:ring-3 focus-visible:ring-ring/50 sm:p-4',
              isOn && 'border-primary bg-primary-soft',
              !isOn && 'border-transparent hover:border-border',
            )}
          >
            <span
              className={cn(
                'flex size-9 shrink-0 items-center justify-center rounded-lg max-sm:hidden',
                tile.iconClassName,
              )}
            >
              <Icon className="size-4" aria-hidden="true" />
            </span>
            <span className="min-w-0">
              <span className={cn('block text-[1.6rem] leading-tight font-bold tabular-nums', tile.countClassName)}>
                {countByStatus[tile.status] ?? '–'}
              </span>
              <span className="block truncate text-caption font-semibold text-muted-foreground">{t(tile.status)}</span>
            </span>
          </button>
        )
      })}
    </div>
  )
}
