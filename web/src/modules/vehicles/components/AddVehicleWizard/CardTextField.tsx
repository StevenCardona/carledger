'use client'

import { Lock } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { InputHTMLAttributes } from 'react'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'

interface CardTextFieldProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'id'> {
  id: string
  /** Left out when a label outside the field names it (`aria-labelledby`). */
  label?: string
  /** Read from the card: shown, not editable (D-38). */
  isLocked: boolean
  errorMessage?: string
}

/** A registration card field: locked with a padlock when the AI read it, editable when it came back empty. */
export function CardTextField({ id, label, isLocked, errorMessage, ...inputProps }: CardTextFieldProps) {
  const t = useTranslations('addVehicle.form')
  const describedBy = isLocked ? `${id}-locked` : `${id}-error`

  return (
    <div className="flex flex-col gap-2">
      {label !== undefined && <Label htmlFor={id}>{label}</Label>}
      <div className="relative">
        <Input
          id={id}
          readOnly={isLocked}
          aria-invalid={errorMessage !== undefined}
          aria-describedby={describedBy}
          className={isLocked ? 'pr-10' : undefined}
          {...inputProps}
        />
        {isLocked && (
          <Lock
            className="pointer-events-none absolute top-1/2 right-3 size-4 -translate-y-1/2 text-muted-foreground"
            aria-hidden="true"
          />
        )}
      </div>
      {isLocked && (
        <span id={`${id}-locked`} className="sr-only">
          {t('lockedHint')}
        </span>
      )}
      <FieldError id={`${id}-error`} message={errorMessage} />
    </div>
  )
}
