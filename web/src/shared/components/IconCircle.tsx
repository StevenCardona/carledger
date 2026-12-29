import type { LucideIcon } from 'lucide-react'
import { cn } from '@/lib/utils'

interface IconCircleProps {
  icon: LucideIcon
  /** Soft background and icon colour; the brand blue by default. */
  className?: string
}

/** The round icon at the start of a card title or a list row. Decorative: the text beside it says the same. */
export function IconCircle({ icon: Icon, className = 'bg-primary-soft text-primary' }: IconCircleProps) {
  return (
    <span className={cn('flex size-9 shrink-0 items-center justify-center rounded-full', className)} aria-hidden="true">
      <Icon className="size-4" />
    </span>
  )
}
