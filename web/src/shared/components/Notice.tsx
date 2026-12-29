import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'

interface NoticeProps {
  tone: 'warning' | 'destructive'
  className?: string
  children: ReactNode
}

const toneColours = {
  warning: 'bg-warning-soft text-warning-text',
  destructive: 'bg-destructive-soft text-destructive-text',
}

/** A message inside a form or a dialog: what went wrong or what to check. Read out as soon as it shows. */
export function Notice({ tone, className, children }: NoticeProps) {
  return (
    <div role="alert" className={cn('flex flex-col gap-1 rounded-xl p-4 text-caption', toneColours[tone], className)}>
      {children}
    </div>
  )
}
