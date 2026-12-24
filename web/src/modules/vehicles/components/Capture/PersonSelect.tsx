'use client'

import { useTranslations } from 'next-intl'
import type { UseFormRegisterReturn } from 'react-hook-form'
import { Label } from '@/components/ui/label'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { usePeople } from '@/shared/hooks/usePeople'

interface PersonSelectProps {
  id: string
  label: string
  /** Empty option text: "El conductor principal" or "Nadie". */
  emptyLabel: string
  /** Incomes can come from "Cliente ocasional". */
  includesGenericClient: boolean
  registration: UseFormRegisterReturn
}

/** Who drove or paid: the account's active people. */
export function PersonSelect({ id, label, emptyLabel, includesGenericClient, registration }: PersonSelectProps) {
  const t = useTranslations('people')
  const peopleQuery = usePeople('Active')
  const people = (peopleQuery.data?.pages ?? [])
    .flatMap((page) => {
      return page.items
    })
    .filter((person) => {
      return includesGenericClient || !person.isGenericClient
    })

  return (
    <div className="flex flex-col gap-1.5">
      <Label htmlFor={id}>{label}</Label>
      <NativeSelect id={id} disabled={peopleQuery.isPending} {...registration}>
        <option value="">{emptyLabel}</option>
        {people.map((person) => {
          return (
            <option key={person.id} value={person.id}>
              {person.isGenericClient ? t('genericClient') : person.fullName}
            </option>
          )
        })}
      </NativeSelect>
    </div>
  )
}
