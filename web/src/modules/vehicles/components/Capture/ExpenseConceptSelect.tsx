'use client'

import { useTranslations } from 'next-intl'
import type { UseFormRegisterReturn } from 'react-hook-form'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { useExpenseConcepts } from '../../hooks/capture/useExpenseConcepts'

interface ExpenseConceptSelectProps {
  id: string
  label: string
  pickLabel: string
  errorMessage: string | undefined
  registration: UseFormRegisterReturn
}

/** What the money was for: every expense concept, by category; always required. */
export function ExpenseConceptSelect({ id, label, pickLabel, errorMessage, registration }: ExpenseConceptSelectProps) {
  const t = useTranslations('common')
  const conceptsQuery = useExpenseConcepts()
  const categories = conceptsQuery.data ?? []
  const loadError = conceptsQuery.isError ? t('listError') : undefined

  return (
    <div className="flex flex-col gap-1.5">
      <FieldLabel htmlFor={id} requirement="required">
        {label}
      </FieldLabel>
      <NativeSelect
        id={id}
        disabled={conceptsQuery.isPending}
        aria-required
        aria-invalid={errorMessage !== undefined}
        aria-describedby={`${id}-error`}
        {...registration}
      >
        <option value="">{conceptsQuery.isPending ? t('loading') : pickLabel}</option>
        {categories.map((category) => {
          return (
            <optgroup key={category.code} label={category.name}>
              {category.concepts.map((concept) => {
                return (
                  <option key={concept.id} value={concept.id}>
                    {concept.name}
                  </option>
                )
              })}
            </optgroup>
          )
        })}
      </NativeSelect>
      <FieldError id={`${id}-error`} message={errorMessage ?? loadError} />
    </div>
  )
}
