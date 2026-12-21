'use client'

import { Building2, FileBadge, Hash, Route, Smartphone, UsersRound, type LucideIcon } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { UseFormRegister } from 'react-hook-form'
import { TextField } from '@/shared/components/TextField'
import type { ModalityDetailName } from '../../models/vehicleCatalog'
import type { VehicleFormValues } from '../../schemas/vehicleFormSchema'

interface ModalityDetailsFieldsProps {
  /** The optional details the chosen modality asks for (catalog `extraData`). */
  detailNames: ModalityDetailName[]
  register: UseFormRegister<VehicleFormValues>
}

const detailIcons: Record<ModalityDetailName, LucideIcon> = {
  platforms: Smartphone,
  company: Building2,
  route: Route,
  internalNumber: Hash,
  operationCardNumber: FileBadge,
  clients: UsersRound,
}

/** Platforms, company, route… only what the modality asks for; all optional. */
export function ModalityDetailsFields({ detailNames, register }: ModalityDetailsFieldsProps) {
  const t = useTranslations('addVehicle.form')

  if (detailNames.length === 0) {
    return null
  }

  return (
    <div className="grid gap-4 sm:grid-cols-2">
      {detailNames.map((detailName) => {
        const id = `vehicle-${detailName}`
        const hint = readHint(detailName, t)
        return (
          <TextField
            key={detailName}
            id={id}
            label={t(detailName)}
            icon={detailIcons[detailName]}
            placeholder={hint}
            {...register(detailName)}
          />
        )
      })}
    </div>
  )
}

function readHint(
  detailName: ModalityDetailName,
  t: (key: 'platformsHint' | 'clientsHint') => string,
): string | undefined {
  if (detailName === 'platforms') {
    return t('platformsHint')
  }
  if (detailName === 'clients') {
    return t('clientsHint')
  }
  return undefined
}
