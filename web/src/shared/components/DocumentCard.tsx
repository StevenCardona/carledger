import type { LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import { HelpTip } from './HelpTip'
import { IconCircle } from './IconCircle'

interface DocumentCardProps {
  icon: LucideIcon
  title: string
  help?: string
  /** The main fact: the number, when it is due, "Vigente". */
  headline?: string
  badge?: ReactNode
  detail?: ReactNode
  /** Buttons at the foot, each one with `flex-1`. */
  actions?: ReactNode
}

/** One document of a vehicle or a person: its name with ⓘ, the main fact with its status, a detail and the buttons. */
export function DocumentCard({ icon, title, help, headline, badge, detail, actions }: DocumentCardProps) {
  return (
    <section className="flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card">
      <div className="flex min-w-0 items-center gap-2.5">
        <IconCircle icon={icon} />
        <h3 className="text-[1.1rem] leading-tight font-bold">{title}</h3>
        {help !== undefined && <HelpTip text={help} topic={title} />}
      </div>
      {headline !== undefined && (
        <div className="flex flex-wrap items-center justify-between gap-2">
          <span className="font-semibold">{headline}</span>
          {badge}
        </div>
      )}
      {detail !== undefined && <div className="text-caption text-muted-foreground">{detail}</div>}
      {actions !== undefined && <div className="mt-auto flex flex-wrap gap-2">{actions}</div>}
    </section>
  )
}
