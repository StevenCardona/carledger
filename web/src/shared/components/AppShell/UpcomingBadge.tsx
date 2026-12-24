import { cn } from '@/lib/utils'

interface UpcomingBadgeProps {
  count: number
  className?: string
}

/** The red count next to "Pendientes"; nothing when there is nothing pending. */
export function UpcomingBadge({ count, className }: UpcomingBadgeProps) {
  if (count <= 0) {
    return null
  }
  const text = count > 99 ? '99+' : String(count)
  return (
    <span
      className={cn(
        'inline-flex min-w-5 items-center justify-center rounded-full bg-destructive-text px-1.5 text-caption leading-5 font-bold text-primary-foreground tabular-nums',
        className,
      )}
    >
      {text}
    </span>
  )
}
