import { Banknote, FileText, Fuel, Receipt, Wrench, type LucideIcon } from 'lucide-react'
import { IconCircle } from '@/shared/components/IconCircle'
import type { MovementCategory } from '@/shared/models/movementCategory'

interface MovementIconProps {
  category: MovementCategory
}

const categoryIcons: Record<MovementCategory, LucideIcon> = {
  fuel: Fuel,
  maintenance: Wrench,
  legal: FileText,
  money: Banknote,
  other: Receipt,
}

const categoryColours: Record<MovementCategory, string> = {
  fuel: 'bg-warning-soft text-warning-text',
  maintenance: 'bg-brand-secondary/15 text-brand-secondary',
  legal: 'bg-info-soft text-info-text',
  money: 'bg-success-soft text-success-text',
  other: 'bg-muted text-muted-foreground',
}

/** The round icon of a movement or reminder row (DESIGN list rows): fuel, maintenance, documents, money. */
export function MovementIcon({ category }: MovementIconProps) {
  return <IconCircle icon={categoryIcons[category]} className={categoryColours[category]} />
}
