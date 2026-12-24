import type { LucideIcon } from 'lucide-react'
import { HelpTip } from '@/shared/components/HelpTip'

interface MetaItemProps {
  icon: LucideIcon
  label: string
  value: string
  /** The ⓘ next to the label, for words that may confuse. */
  help?: string
}

/** One fact of the vehicle sheet (wireframe 06 meta grid): icon, small label and the value. */
export function MetaItem({ icon: Icon, label, value, help }: MetaItemProps) {
  return (
    <div className="flex min-w-0 items-center gap-2.5">
      <span className="flex size-9 shrink-0 items-center justify-center rounded-lg bg-muted text-muted-foreground">
        <Icon className="size-4" aria-hidden="true" />
      </span>
      <div className="min-w-0">
        <span className="flex items-center gap-1 text-caption text-muted-foreground">
          {label}
          {help !== undefined && <HelpTip text={help} topic={label} />}
        </span>
        <span className="block truncate font-semibold">{value}</span>
      </div>
    </div>
  )
}
