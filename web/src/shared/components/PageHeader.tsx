import type { ReactNode } from 'react'

interface PageHeaderProps {
  title: string
  subtitle: string
  /** The page's main action or its "⋯" menu, on the right (wraps below on a phone). */
  actions?: ReactNode
}

/** Title and one-line subtitle, the same on every list page (DESIGN §6.9). */
export function PageHeader({ title, subtitle, actions }: PageHeaderProps) {
  return (
    <header className="flex flex-wrap items-center justify-between gap-4">
      <div>
        <h1 className="text-h1">{title}</h1>
        <p className="mt-1 text-muted-foreground">{subtitle}</p>
      </div>
      {actions}
    </header>
  )
}
