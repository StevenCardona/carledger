'use client'

import type { LucideIcon } from 'lucide-react'
import type { InputHTMLAttributes } from 'react'
import { cn } from '@/lib/utils'

interface GroupedNumberInputProps extends Omit<
  InputHTMLAttributes<HTMLInputElement>,
  'value' | 'onChange' | 'type' | 'inputMode' | 'prefix'
> {
  /** Only digits ("45000000"); the field shows them grouped ("45.000.000"). */
  value: string
  onChange: (digits: string) => void
  /** Says at a glance what the field is. */
  icon?: LucideIcon
  /** Shown before the number, e.g. "$". */
  prefix?: string
  /** Shown after the number, e.g. "km" or "COP". */
  suffix?: string
}

const groupedNumberFormat = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 0, useGrouping: 'always' })

/** A whole number typed with Colombian thousands separators (km, pesos); the form keeps only the digits. */
export function GroupedNumberInput({
  value,
  onChange,
  icon: Icon,
  prefix,
  suffix,
  className,
  ...inputProps
}: GroupedNumberInputProps) {
  const shownValue = value === '' ? '' : groupedNumberFormat.format(Number(value))

  return (
    <div
      className={cn(
        'flex h-11 items-center gap-2 rounded-lg border border-input bg-card px-3 transition-colors focus-within:border-ring focus-within:ring-3 focus-within:ring-ring/50 has-aria-invalid:border-destructive',
        className,
      )}
    >
      {Icon !== undefined && <Icon className="size-4 shrink-0 text-muted-foreground" aria-hidden="true" />}
      {prefix !== undefined && <span className="text-muted-foreground">{prefix}</span>}
      <input
        {...inputProps}
        type="text"
        inputMode="numeric"
        autoComplete="off"
        value={shownValue}
        onChange={(event) => {
          const digits = event.target.value.replace(/\D/g, '')
          onChange(digits)
        }}
        className="h-full min-w-0 flex-1 bg-transparent text-body tabular-nums outline-none"
      />
      {suffix !== undefined && <span className="text-caption text-muted-foreground">{suffix}</span>}
    </div>
  )
}
