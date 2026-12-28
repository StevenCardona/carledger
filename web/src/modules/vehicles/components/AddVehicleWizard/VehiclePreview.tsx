'use client'

import { CarFront } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { formatKm } from '@/shared/utils/formatKm'
import type { ServiceType } from '@/shared/models/serviceType'
import { VehiclePlate } from '@/shared/components/VehiclePlate'

interface VehiclePreviewProps {
  brand: string
  line: string
  plate: string
  municipalityName: string
  service: ServiceType | null
  year: string
  modalityName: string | null
  /** Digits only; empty while not typed. */
  km: string
  /** The line under the preview, different on each step; none on the confirm step. */
  note?: string
  /** Confirm step: year, city and km as rows instead of one caption line. */
  showsSummaryRows?: boolean
}

/** "Vista previa" on the right of every step after the photo (wireframes 05b–05d): the vehicle as it will look. */
export function VehiclePreview({
  brand,
  line,
  plate,
  municipalityName,
  service,
  year,
  modalityName,
  km,
  note,
  showsSummaryRows = false,
}: VehiclePreviewProps) {
  const t = useTranslations()
  const serviceName = service === null ? null : t(`serviceTypes.${service}`)
  const captionParts = [year, serviceName, modalityName, municipalityName].filter((part) => {
    return part !== null && part !== ''
  })
  const kmText = km === '' ? '—' : formatKm(Number(km))

  return (
    <aside className="flex flex-col gap-2.5 rounded-2xl bg-card p-6 shadow-card desktop:sticky desktop:top-6">
      <span className="text-caption text-muted-foreground">{t('addVehicle.preview.title')}</span>
      <div className="flex h-[120px] items-center justify-center rounded-[10px] bg-gradient-to-br from-border to-background text-muted-foreground">
        <CarFront className="size-10" aria-hidden="true" />
      </div>
      <div className="mt-1 flex flex-wrap items-center gap-2.5">
        <span className="text-h3">
          {brand} {line}
        </span>
        {plate !== '' && <VehiclePlate plate={plate} city={municipalityName} isPublic={service === 'Public'} />}
      </div>
      {!showsSummaryRows && <span className="text-caption text-muted-foreground">{captionParts.join(' · ')}</span>}
      {showsSummaryRows && (
        <dl className="text-caption">
          <div className="flex justify-between gap-4 py-2">
            <dt className="text-muted-foreground">{t('addVehicle.preview.year')}</dt>
            <dd className="font-semibold">{year}</dd>
          </div>
          <div className="flex justify-between gap-4 border-t py-2">
            <dt className="text-muted-foreground">{t('addVehicle.preview.municipality')}</dt>
            <dd className="text-right font-semibold">{municipalityName}</dd>
          </div>
          <div className="flex justify-between gap-4 border-t py-2">
            <dt className="text-muted-foreground">{t('addVehicle.preview.km')}</dt>
            <dd className="font-semibold">{kmText}</dd>
          </div>
        </dl>
      )}
      {note !== undefined && <p className="mt-1 text-caption text-muted-foreground">{note}</p>}
    </aside>
  )
}
