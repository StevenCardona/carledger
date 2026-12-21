import type { ReactNode } from 'react'

interface WizardActionsProps {
  /** Cancelar or Atrás, on the left. */
  start: ReactNode
  /** The step's main action, on the right. */
  end: ReactNode
}

/** The bottom bar of every step (wireframes 05a–05d): a line above, back on the left, forward on the right. */
export function WizardActions({ start, end }: WizardActionsProps) {
  return (
    <div className="mt-6 flex flex-wrap items-center justify-between gap-4 border-t pt-6">
      {start}
      <div className="flex flex-wrap gap-4">{end}</div>
    </div>
  )
}
