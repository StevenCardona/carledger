'use client'

import { Lock, type LucideIcon } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { ComponentProps, ReactNode } from 'react'
import { Input } from '@/components/ui/input'
import { cn } from '@/lib/utils'
import type { FieldRequirement } from '@/shared/models/fieldRequirement'
import { FieldError } from './FieldError'
import { FieldLabel } from './FieldLabel'

interface TextFieldProps extends Omit<ComponentProps<'input'>, 'id'> {
  id: string
  /** Left out when a label outside the field names it (`aria-labelledby`). */
  label?: string
  /** Marks the label with "*" or "(opcional)"; a locked field shows no mark. */
  requirement?: FieldRequirement
  /** Says at a glance what the field is (KB §16.1: simple, visual). */
  icon?: LucideIcon
  /** The ⓘ next to the label: explanations go there, not under the field (D-41). */
  help?: ReactNode
  /** Read from a document by the AI: shown with a padlock, not editable (D-38). */
  isLocked?: boolean
  errorMessage?: string
}

/** A labelled text field with an optional icon, padlock and error; the same in every form. */
export function TextField({
  id,
  label,
  requirement,
  icon: Icon,
  help,
  isLocked = false,
  errorMessage,
  className,
  ...inputProps
}: TextFieldProps) {
  const t = useTranslations('common')
  const describedBy = isLocked ? `${id}-locked` : `${id}-error`

  return (
    <div className="flex flex-col gap-2">
      {label !== undefined && (
        <div className="flex items-center gap-1">
          <FieldLabel htmlFor={id} requirement={isLocked ? undefined : requirement}>
            {label}
          </FieldLabel>
          {help}
        </div>
      )}
      <div className="relative">
        {Icon !== undefined && (
          <Icon
            className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
            aria-hidden="true"
          />
        )}
        <Input
          id={id}
          readOnly={isLocked}
          aria-required={requirement === 'required'}
          aria-invalid={errorMessage !== undefined}
          aria-describedby={describedBy}
          className={cn(Icon !== undefined && 'pl-9', isLocked && 'pr-10', className)}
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
