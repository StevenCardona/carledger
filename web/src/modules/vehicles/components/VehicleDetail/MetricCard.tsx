import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { HelpTip } from '@/shared/components/HelpTip'

interface MetricCardProps {
  icon: LucideIcon
  iconClassName: string
  label: string
  help?: string
  value: string
  valueClassName?: string
  unit?: string
  foot: ReactNode
}

/** One figure of the month (DESIGN metric card): icon and label, the big number, and a line below. */
export function MetricCard({
  icon: Icon,
  iconClassName,
  label,
  help,
  value,
  valueClassName,
  unit,
  foot,
}: MetricCardProps) {
  return (
    <div className="flex min-w-0 flex-col gap-2 rounded-xl border p-3">
      <div className="flex items-center gap-2.5">
        <span className={cn('flex size-8 shrink-0 items-center justify-center rounded-lg', iconClassName)}>
          <Icon className="size-4" aria-hidden="true" />
        </span>
        <span className="flex items-center gap-1 text-caption font-semibold text-muted-foreground">
          {label}
          {help !== undefined && <HelpTip text={help} topic={label} />}
        </span>
      </div>
      <div className={cn('truncate text-[1.6rem] leading-tight font-bold tabular-nums', valueClassName)}>
        {value}
        {unit !== undefined && <span className="ml-1 text-caption font-semibold text-muted-foreground">{unit}</span>}
      </div>
      <div className="flex items-center justify-between gap-2 text-caption text-muted-foreground">{foot}</div>
    </div>
  )
}
