'use client'

import { BadgeCheck, UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { formatKm } from '@/shared/utils/formatKm'
import type { VehicleListItem } from '../models/vehicleListItem'
import { VehiclePhoto } from './VehiclePhoto'

interface VehicleCardProps {
  vehicle: VehicleListItem
  /** The modality's Spanish name from the catalog ("Plataforma de transporte"). */
  modalityName: string
}

/** A vehicle in Mis vehículos (wireframe 04): photos, plate and city, make, line and year, and what it does. */
export function VehicleCard({ vehicle, modalityName }: VehicleCardProps) {
  const t = useTranslations()
  const vehicleName = `${vehicle.makeName} ${vehicle.lineName}`
  const photoIds = orderCoverFirst(vehicle.photoIds, vehicle.coverPhotoId)

  return (
    <article className="flex flex-col rounded-xl bg-card shadow-card">
      <VehiclePhoto vehicleId={vehicle.id} photoIds={photoIds} vehicleName={vehicleName} />
      <div className="flex flex-col gap-3 p-4">
        <div className="flex flex-wrap items-center gap-2">
          <span className="inline-flex items-center gap-1 rounded-full bg-success-soft px-2 py-0.5 text-caption font-semibold text-success-text">
            <BadgeCheck className="size-4" aria-hidden="true" />
            {t('vehicles.verified')}
          </span>
          {!vehicle.isInUserName && (
            <span className="inline-flex items-center gap-1 rounded-full bg-warning-soft px-2 py-0.5 text-caption font-semibold text-warning-text">
              <UserRound className="size-4" aria-hidden="true" />
              {t('vehicles.notInUserName')}
            </span>
          )}
        </div>
        <div>
          <p className="flex flex-wrap items-baseline gap-x-2">
            <span className="rounded-md border-2 border-foreground px-2 font-mono text-h3 tracking-wider">
              {vehicle.plate}
            </span>
            <span className="text-caption text-muted-foreground">{vehicle.municipalityName}</span>
          </p>
          <h2 className="mt-2 text-h3">
            {vehicleName} <span className="font-normal text-muted-foreground">{vehicle.year}</span>
          </h2>
        </div>
        <dl className="grid grid-cols-2 gap-x-4 gap-y-2 text-caption">
          <div>
            <dt className="text-muted-foreground">{t('vehicles.service')}</dt>
            <dd className="font-semibold">{t(`serviceTypes.${vehicle.service}`)}</dd>
          </div>
          <div>
            <dt className="text-muted-foreground">{t('vehicles.modality')}</dt>
            <dd className="font-semibold">{modalityName}</dd>
          </div>
          <div>
            <dt className="text-muted-foreground">{t('vehicles.km')}</dt>
            <dd className="font-semibold">{formatKm(vehicle.currentKm)}</dd>
          </div>
        </dl>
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
