'use client'

import { Banknote, type LucideIcon } from 'lucide-react'
import type { ReactNode } from 'react'
import { type Control, Controller, type FieldPath, type FieldValues } from 'react-hook-form'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import type { FieldRequirement } from '@/shared/models/fieldRequirement'

interface MoneyFieldProps<TValues extends FieldValues> {
  id: string
  label: string
  requirement: FieldRequirement
  control: Control<TValues>
  name: FieldPath<TValues>
  icon?: LucideIcon
  /** The ⓘ next to the label. */
  help?: ReactNode
  errorMessage: string | undefined
  autoFocus?: boolean
}

/** A peso amount with "$" and thousands grouped; the same in every form. */
export function MoneyField<TValues extends FieldValues>({
  id,
  label,
  requirement,
  control,
  name,
  icon = Banknote,
  help,
  errorMessage,
  autoFocus,
}: MoneyFieldProps<TValues>) {
  return (
    <div className="flex flex-col gap-1.5">
      <div className="flex items-center gap-1">
        <FieldLabel htmlFor={id} requirement={requirement}>
          {label}
        </FieldLabel>
        {help}
      </div>
      <Controller
        control={control}
        name={name}
        render={({ field }) => {
          return (
            <GroupedNumberInput
              id={id}
              icon={icon}
              prefix="$"
              autoFocus={autoFocus}
              value={field.value}
              onChange={field.onChange}
              onBlur={field.onBlur}
              aria-required={requirement === 'required'}
              aria-invalid={errorMessage !== undefined}
              aria-describedby={`${id}-error`}
            />
          )
        }}
      />
      <FieldError id={`${id}-error`} message={errorMessage} />
    </div>
  )
}
