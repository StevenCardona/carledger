'use client'

import { ChevronDown } from 'lucide-react'
import { Button } from '@/components/ui/button'

interface DetailsToggleProps {
  label: string
  isOpen: boolean
  onToggle: () => void
}

/** "Agregar detalles (…) ⌄": the optional fields stay folded so the dialog asks only for what is needed. */
export function DetailsToggle({ label, isOpen, onToggle }: DetailsToggleProps) {
  return (
    <Button
      type="button"
      variant="link"
      className="h-auto self-start px-0 text-left whitespace-normal"
      aria-expanded={isOpen}
      onClick={onToggle}
    >
      {label}
      <ChevronDown className={isOpen ? 'rotate-180' : ''} aria-hidden="true" />
    </Button>
  )
}
