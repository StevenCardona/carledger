'use client'

import { ArrowRight, Fuel, Gauge, UserRound } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { formatKm } from '@/shared/utils/formatKm'
import { shortenName } from '@/shared/utils/shortenName'
import { useVehicleAlert } from '../hooks/useVehicleAlert'
import type { VehicleListItem } from '../models/vehicleListItem'
import { VehicleMonthFigures } from './VehicleMonthFigures'
import { VehiclePhoto } from './VehiclePhoto'

interface VehicleCardProps {
  vehicle: VehicleListItem
  /** The modality's Spanish name from the catalog ("Plataforma de transporte"). */
  modalityName: string
}

/** A vehicle in Mis vehículos (wireframe 04): photo, facts, driver, km per gallon and this month's figures. */
export function VehicleCard({ vehicle, modalityName }: VehicleCardProps) {
  const t = useTranslations()
  const vehicleName = `${vehicle.makeName} ${vehicle.lineName}`
  const photoIds = orderCoverFirst(vehicle.photoIds, vehicle.coverPhotoId)
  const figures = vehicle.figures
  const mostUrgent = figures?.mostUrgent ?? null
  const mainDriver = vehicle.assignedPeople.at(0)
  const alert = useVehicleAlert(mostUrgent)

  return (
    <article className="group relative flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card transition hover:-translate-y-0.5 hover:shadow-lg">
      <VehiclePhoto
        vehicleId={vehicle.id}
        photoIds={photoIds}
        vehicleName={vehicleName}
        plate={vehicle.plate}
        city={vehicle.municipalityName}
        isPublic={vehicle.service === 'Public'}
        alert={alert}
      />
      <div className="flex flex-wrap items-baseline gap-2">
        <h2 className="text-[1.05rem] font-semibold">
          {/* The link covers the whole card; the photo buttons stay above it. */}
          <Link
            href={`/vehicles/${vehicle.id}`}
            className="outline-none after:absolute after:inset-0 after:rounded-2xl group-hover:text-primary focus-visible:after:ring-3 focus-visible:after:ring-ring/50"
          >
            {vehicleName}
          </Link>
        </h2>
        <span className="font-semibold text-muted-foreground">{vehicle.year}</span>
      </div>
      <dl className="grid grid-cols-[auto_1fr] gap-x-3 gap-y-1 text-caption">
        <dt className="text-muted-foreground">{t('vehicles.service')}</dt>
        <dd className="truncate font-semibold">{t(`serviceTypes.${vehicle.service}`)}</dd>
        <dt className="text-muted-foreground">{t('vehicles.modality')}</dt>
        <dd className="truncate font-semibold">{modalityName}</dd>
        {mainDriver !== undefined && (
          <>
            <dt className="text-muted-foreground">{t('vehicles.driver')}</dt>
            <dd className="truncate font-semibold">{shortenName(mainDriver.fullName)}</dd>
          </>
        )}
      </dl>
      <div className="flex flex-wrap items-center gap-6 text-caption text-muted-foreground">
        <span className="flex items-center gap-1.5">
          <Gauge className="size-4" aria-hidden="true" />
          {formatKm(vehicle.currentKm)}
        </span>
        {figures !== null && figures.kmPerUnit !== null && (
          <span className="flex items-center gap-1.5">
            <Fuel className="size-4" aria-hidden="true" />
            {t('vehicles.kmPerUnit', { value: kmPerUnitFormat.format(figures.kmPerUnit) })}
          </span>
        )}
        {!vehicle.isInUserName && (
          <span className="inline-flex items-center gap-1 rounded-full bg-warning-soft px-2 py-0.5 text-caption font-semibold text-warning-text">
            <UserRound className="size-3.5" aria-hidden="true" />
            {t('vehicles.notInUserName')}
          </span>
        )}
      </div>
      {figures !== null && <VehicleMonthFigures figures={figures} />}
      <span
        className="mt-auto flex items-center justify-end gap-1 text-caption font-semibold text-primary"
        aria-hidden="true"
      >
        {t('vehicles.seeDetail')}
        <ArrowRight className="size-4 transition-transform group-hover:translate-x-0.5" />
      </span>
    </article>
  )
}

const kmPerUnitFormat = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 1 })

function orderCoverFirst(photoIds: string[], coverPhotoId: string | null): string[] {
  if (coverPhotoId === null) {
    return photoIds
  }
  const otherPhotoIds = photoIds.filter((photoId) => {
    return photoId !== coverPhotoId
  })
  return [coverPhotoId, ...otherPhotoIds]
}
