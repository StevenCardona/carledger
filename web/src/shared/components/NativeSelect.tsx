import { ChevronDown, type LucideIcon } from 'lucide-react'
import type { SelectHTMLAttributes } from 'react'
import { cn } from '@/lib/utils'

/** The browser's own select, styled like `Input`: on a phone it opens the system picker. */
interface NativeSelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
  /** Says at a glance what the field is. */
  icon?: LucideIcon
}

export function NativeSelect({ icon: Icon, className, children, ...selectProps }: NativeSelectProps) {
  return (
    <div className="relative">
      {Icon !== undefined && (
        <Icon
          className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
          aria-hidden="true"
        />
      )}
      <select
        {...selectProps}
        className={cn(
          'h-11 w-full appearance-none rounded-lg border border-input bg-card pr-10 text-body transition-colors outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-50 aria-invalid:border-destructive',
          Icon !== undefined ? 'pl-9' : 'pl-3',
          className,
        )}
      >
        {children}
      </select>
      <ChevronDown
        className="pointer-events-none absolute top-1/2 right-3 size-4 -translate-y-1/2 text-muted-foreground"
        aria-hidden="true"
      />
    </div>
  )
}
