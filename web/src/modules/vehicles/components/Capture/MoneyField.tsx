'use client'

import { Banknote } from 'lucide-react'
import { type Control, Controller, type FieldPath, type FieldValues } from 'react-hook-form'
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'

interface MoneyFieldProps<TValues extends FieldValues> {
  id: string
  label: string
  control: Control<TValues>
  name: FieldPath<TValues>
  errorMessage: string | undefined
  autoFocus?: boolean
}

/** A peso amount with "$" and thousands grouped; the first field of every capture dialog. */
export function MoneyField<TValues extends FieldValues>({
  id,
  label,
  control,
  name,
  errorMessage,
  autoFocus,
}: MoneyFieldProps<TValues>) {
  return (
    <div className="flex flex-col gap-1.5">
      <Label htmlFor={id}>{label}</Label>
      <Controller
        control={control}
        name={name}
        render={({ field }) => {
          return (
            <GroupedNumberInput
              id={id}
              icon={Banknote}
              prefix="$"
              autoFocus={autoFocus}
              value={field.value}
              onChange={field.onChange}
              onBlur={field.onBlur}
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
