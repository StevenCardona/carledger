import type { ReactNode } from 'react'
import type { MovementCategory } from '@/shared/models/movementCategory'
import { MovementIcon } from './Figures/MovementIcon'

interface ListRowProps {
  category: MovementCategory
  title: string
  detail: string
  /** The right side: an amount, a badge or a button. */
  children?: ReactNode
}

/** One row of a list inside a card: icon, what it is with a line under it, and the figure or action. Goes in a `<ul>`. */
export function ListRow({ category, title, detail, children }: ListRowProps) {
  return (
    <li className="flex items-center gap-3 border-t py-3 first:border-t-0 first:pt-0">
      <MovementIcon category={category} />
      <div className="min-w-0 flex-1">
        <div className="font-semibold">{title}</div>
        <span className="block text-caption text-muted-foreground">{detail}</span>
      </div>
      {children}
    </li>
  )
}
