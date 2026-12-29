'use client'

import { cn } from '@/lib/utils'

export interface ChoiceChipOption<TValue extends string | number> {
  value: TValue
  label: string
}

interface ChoiceChipsProps<TValue extends string | number> {
  /** Id of the element that names the group. */
  labelledBy: string
  value: TValue | null
  options: ChoiceChipOption<TValue>[]
  onChange: (value: TValue) => void
  disabled?: boolean
  /** On the phone the chips stay in one line that scrolls sideways instead of taking several. */
  isOneLineOnPhone?: boolean
}

/** A few options always in sight (DESIGN chips): one tap instead of a dropdown; the selected one is filled blue. */
export function ChoiceChips<TValue extends string | number>({
  labelledBy,
  value,
  options,
  onChange,
  disabled = false,
  isOneLineOnPhone = false,
}: ChoiceChipsProps<TValue>) {
  return (
    <div
      role="radiogroup"
      aria-labelledby={labelledBy}
      className={cn(
        'flex flex-wrap gap-2',
        isOneLineOnPhone && 'max-sm:-mx-4 max-sm:flex-nowrap max-sm:overflow-x-auto max-sm:px-4 max-sm:py-1',
      )}
    >
      {options.map((option) => {
        const isSelected = option.value === value
        return (
          <button
            key={option.value}
            type="button"
            role="radio"
            aria-checked={isSelected}
            disabled={disabled}
            onClick={() => {
              onChange(option.value)
            }}
            className={cn(
              'min-h-11 shrink-0 rounded-full border px-4 text-caption font-semibold transition-colors outline-none focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60',
              isSelected && 'border-primary bg-primary text-primary-foreground',
              !isSelected && 'bg-card text-muted-foreground enabled:hover:border-primary enabled:hover:text-primary',
            )}
          >
            {option.label}
          </button>
        )
      })}
    </div>
  )
}
