'use client'

import type { LucideIcon } from 'lucide-react'
import { Controller, type Control } from 'react-hook-form'
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import type { VehicleFormValues } from '../../schemas/vehicleFormSchema'

interface MoneyFieldProps {
  id: string
  label: string
  control: Control<VehicleFormValues>
  name: 'purchasePrice' | 'taxAppraisal'
  icon: LucideIcon
  errorMessage: string | undefined
}

/** An amount in pesos shown as "$ 45.000.000 COP" while typing. */
export function MoneyField({ id, label, control, name, icon, errorMessage }: MoneyFieldProps) {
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
              icon={icon}
              prefix="$"
              suffix="COP"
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
