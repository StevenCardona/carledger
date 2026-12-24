import { cn } from '@/lib/utils'

interface SparklineProps {
  values: number[]
  className: string
}

/** Tiny bars of the last months in the metric head; the current month is the solid one. */
export function Sparkline({ values, className }: SparklineProps) {
  const largest = Math.max(...values, 0)
  if (largest <= 0) {
    return null
  }
  return (
    <span className={cn('flex h-7 w-21 items-end gap-0.5 max-sm:hidden', className)} aria-hidden="true">
      {values.map((value, valueIndex) => {
        const isLast = valueIndex === values.length - 1
        const height = Math.max(Math.round((value / largest) * 100), 4)
        return (
          <span
            key={valueIndex}
            className={cn('flex-1 rounded-t-sm bg-current', !isLast && 'opacity-30')}
            style={{ height: `${height}%` }}
          />
        )
      })}
    </span>
  )
}
