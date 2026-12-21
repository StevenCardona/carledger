'use client'

import { Gauge, UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { formatKm } from '@/shared/utils/formatKm'
import type { VehicleListItem } from '../models/vehicleListItem'
import { VehiclePhoto } from './VehiclePhoto'

interface VehicleCardProps {
  vehicle: VehicleListItem
  /** The modality's Spanish name from the catalog ("Plataforma de transporte"). */
  modalityName: string
}

/**
 * A vehicle in Mis vehículos (wireframe 04). Driver (FE-06), km per gallon and the month figures (FE-09)
 * take their place in the card when their specs land.
 */
export function VehicleCard({ vehicle, modalityName }: VehicleCardProps) {
  const t = useTranslations()
  const vehicleName = `${vehicle.makeName} ${vehicle.lineName}`
  const photoIds = orderCoverFirst(vehicle.photoIds, vehicle.coverPhotoId)

  return (
    <article className="flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card transition hover:-translate-y-0.5 hover:shadow-lg">
      <VehiclePhoto
        vehicleId={vehicle.id}
        photoIds={photoIds}
        vehicleName={vehicleName}
        plate={vehicle.plate}
        city={vehicle.municipalityName}
        isPublic={vehicle.service === 'Public'}
      />
      <div className="flex flex-wrap items-baseline gap-2">
        <h2 className="text-[1.05rem] font-semibold">{vehicleName}</h2>
        <span className="font-semibold text-muted-foreground">{vehicle.year}</span>
      </div>
      <dl className="grid grid-cols-[auto_1fr] gap-x-3 gap-y-1 text-caption">
        <dt className="text-muted-foreground">{t('vehicles.service')}</dt>
        <dd className="truncate font-semibold">{t(`serviceTypes.${vehicle.service}`)}</dd>
        <dt className="text-muted-foreground">{t('vehicles.modality')}</dt>
        <dd className="truncate font-semibold">{modalityName}</dd>
      </dl>
      <div className="flex flex-wrap items-center gap-6 text-caption text-muted-foreground">
        <span className="flex items-center gap-1.5">
          <Gauge className="size-4" aria-hidden="true" />
          {formatKm(vehicle.currentKm)}
        </span>
        {!vehicle.isInUserName && (
          <span className="inline-flex items-center gap-1 rounded-full bg-warning-soft px-2 py-0.5 text-xs font-semibold text-warning-text">
            <UserRound className="size-3.5" aria-hidden="true" />
            {t('vehicles.notInUserName')}
          </span>
        )}
      </div>
    </article>
  )
}

function orderCoverFirst(photoIds: string[], coverPhotoId: string | null): string[] {
  if (coverPhotoId === null) {
    return photoIds
  }
  const otherPhotoIds = photoIds.filter((photoId) => {
    return photoId !== coverPhotoId
  })
  return [coverPhotoId, ...otherPhotoIds]
}
