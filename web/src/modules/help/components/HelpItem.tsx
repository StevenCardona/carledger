import { ChevronDown, type LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'

interface HelpItemProps {
  icon: LucideIcon
  question: string
  children: ReactNode
}

/** A question that opens to its answer (native details: works with keyboard and screen readers). */
export function HelpItem({ icon: Icon, question, children }: HelpItemProps) {
  return (
    <details className="group border-t py-1 first-of-type:border-t-0">
      <summary className="flex min-h-12 cursor-pointer list-none items-center gap-3 py-2 font-semibold [&::-webkit-details-marker]:hidden">
        <span
          className="flex size-9 shrink-0 items-center justify-center rounded-full bg-muted text-muted-foreground"
          aria-hidden="true"
        >
          <Icon className="size-4" />
        </span>
        <span className="min-w-0 flex-1">{question}</span>
        <ChevronDown
          className="size-4 shrink-0 text-muted-foreground transition-transform group-open:rotate-180"
          aria-hidden="true"
        />
      </summary>
      <div className="pb-3 pl-12 text-muted-foreground">{children}</div>
    </details>
  )
}
