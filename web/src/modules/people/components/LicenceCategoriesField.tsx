'use client'

import { Plus, Trash2 } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { type Control, type UseFormRegister, useFieldArray } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { licenceCategories } from '../constants/licenceCategories'
import type { PersonFormValues } from '../schemas/personFormSchema'

interface LicenceCategoriesFieldProps {
  control: Control<PersonFormValues>
  register: UseFormRegister<PersonFormValues>
}

/** The licence categories with their due dates; a photo of the licence fills them by itself. */
export function LicenceCategoriesField({ control, register }: LicenceCategoriesFieldProps) {
  const t = useTranslations('people.form')
  const { fields, append, remove } = useFieldArray({ control, name: 'licenceCategories' })

  return (
    <div className="flex flex-col gap-2">
      <FieldLabel requirement="optional">{t('licenceCategories')}</FieldLabel>
      {fields.map((field, index) => {
        return (
          <div key={field.id} className="flex items-center gap-2">
            <NativeSelect
              aria-label={t('category')}
              className="w-28"
              {...register(`licenceCategories.${index}.category`)}
            >
              {licenceCategories.map((category) => {
                return (
                  <option key={category} value={category}>
                    {category}
                  </option>
                )
              })}
            </NativeSelect>
            <input
              type="date"
              aria-label={t('expiryDate')}
              className="h-11 min-w-0 flex-1 rounded-lg border border-input bg-card px-3"
              {...register(`licenceCategories.${index}.expiryDate`)}
            />
            <Button
              type="button"
              variant="ghost"
              size="icon"
              aria-label={t('removeCategory')}
              onClick={() => {
                remove(index)
              }}
            >
              <Trash2 aria-hidden="true" />
            </Button>
          </div>
        )
      })}
      <Button
        type="button"
        variant="outline"
        size="sm"
        className="self-start"
        onClick={() => {
          append({ category: licenceCategories[0], expiryDate: '' })
        }}
      >
        <Plus aria-hidden="true" />
        {t('addCategory')}
      </Button>
    </div>
  )
}
