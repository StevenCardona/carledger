'use client'

import { useTranslations } from 'next-intl'
import type { UseFormRegisterReturn } from 'react-hook-form'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { usePeople } from '@/shared/hooks/usePeople'
import type { FieldRequirement } from '@/shared/models/fieldRequirement'

interface PersonSelectProps {
  id: string
  label: string
  requirement: FieldRequirement
  /** Empty option text: "El conductor principal" or "Nadie". */
  emptyLabel: string
  /** Incomes can come from "Cliente ocasional". */
  includesGenericClient: boolean
  errorMessage?: string
  registration: UseFormRegisterReturn
}

/** Who drove or paid: the account's active people. */
export function PersonSelect({
  id,
  label,
  requirement,
  emptyLabel,
  includesGenericClient,
  errorMessage,
  registration,
}: PersonSelectProps) {
  const t = useTranslations('people')
  const tCommon = useTranslations('common')
  const peopleQuery = usePeople('Active')
  const people = (peopleQuery.data?.pages ?? [])
    .flatMap((page) => {
      return page.items
    })
    .filter((person) => {
      return includesGenericClient || !person.isGenericClient
    })
  const loadError = peopleQuery.isError ? tCommon('listError') : undefined

  return (
    <div className="flex flex-col gap-1.5">
      <FieldLabel htmlFor={id} requirement={requirement}>
        {label}
      </FieldLabel>
      <NativeSelect
        id={id}
        disabled={peopleQuery.isPending}
        aria-required={requirement === 'required'}
        aria-invalid={errorMessage !== undefined}
        aria-describedby={`${id}-error`}
        {...registration}
      >
        <option value="">{peopleQuery.isPending ? tCommon('loading') : emptyLabel}</option>
        {people.map((person) => {
          return (
            <option key={person.id} value={person.id}>
              {person.isGenericClient ? t('genericClient') : person.fullName}
            </option>
          )
        })}
      </NativeSelect>
      <FieldError id={`${id}-error`} message={errorMessage ?? loadError} />
    </div>
  )
}
