import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'

interface EmptyStateProps {
  icon: LucideIcon
  title: string
  description: string
  /** The button that fills the empty place (KB §16.1: empty states teach and invite). */
  action?: ReactNode
}

/** What goes in an empty place and how to fill it. */
export function EmptyState({ icon: Icon, title, description, action }: EmptyStateProps) {
  return (
    <section className="flex flex-col items-center gap-2 rounded-xl bg-card px-4 py-12 text-center shadow-card">
      <Icon className="size-10 text-border" aria-hidden="true" />
      <h2 className="font-semibold text-foreground">{title}</h2>
      <p className="max-w-md text-muted-foreground">{description}</p>
      {action !== undefined && <div className="mt-2">{action}</div>}
    </section>
  )
}
