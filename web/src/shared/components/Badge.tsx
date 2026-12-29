import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

export type BadgeTone = 'success' | 'warning' | 'destructive' | 'neutral'

interface BadgeProps {
  tone: BadgeTone
  icon?: LucideIcon
  className?: string
  children: ReactNode
}

const toneColours: Record<BadgeTone, string> = {
  success: 'bg-success-soft text-success-text',
  warning: 'bg-warning-soft text-warning-text',
  destructive: 'bg-destructive-soft text-destructive-text',
  neutral: 'bg-muted text-muted-foreground',
}

/** The small pill of the whole app: a word on the soft colour of what it means (never the colour alone). */
export function Badge({ tone, icon: Icon, className, children }: BadgeProps) {
  return (
    <span
      className={cn(
        'inline-flex shrink-0 items-center justify-center gap-1 rounded-full px-2.5 py-0.5 text-caption font-semibold whitespace-nowrap',
        toneColours[tone],
        className,
      )}
    >
      {Icon !== undefined && <Icon className="size-3.5 shrink-0" aria-hidden="true" />}
      {children}
    </span>
  )
}
