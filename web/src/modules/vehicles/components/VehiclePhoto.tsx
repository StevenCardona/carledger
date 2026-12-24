'use client'

import { BadgeCheck, CarFront } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { cn } from '@/lib/utils'
import { useVehiclePhoto } from '../hooks/useVehiclePhoto'
import { PhotoImage } from './PhotoImage'
import { VehiclePlate } from './VehiclePlate'

interface VehiclePhotoProps {
  vehicleId: string
  /** Cover first. */
  photoIds: string[]
  vehicleName: string
  plate: string
  city: string
  isPublic: boolean
  /** The most urgent pending item ("SOAT · 12 días"); it takes the place of "Verificado". */
  alert?: { text: string; isOverdue: boolean }
}

/** The top of a vehicle card (wireframe 04): photos with dots, "Verificado" on the right and the plate on the left. */
export function VehiclePhoto({ vehicleId, photoIds, vehicleName, plate, city, isPublic, alert }: VehiclePhotoProps) {
  const t = useTranslations('vehicles')
  const [photoIndex, setPhotoIndex] = useState(0)
  const photoId = photoIds.length > 0 ? photoIds[photoIndex] : null
  const photoQuery = useVehiclePhoto(vehicleId, photoId ?? null)
  const hasSeveralPhotos = photoIds.length > 1

  return (
    <div className="relative h-[120px] overflow-hidden rounded-[10px] bg-gradient-to-br from-border to-background">
      {photoQuery.data !== undefined && (
        <PhotoImage photo={photoQuery.data} alt={t('photoAlt', { vehicle: vehicleName })} />
      )}
      {photoId === null && (
        <div className="flex size-full items-center justify-center text-muted-foreground">
          <CarFront className="size-10" aria-hidden="true" />
          <span className="sr-only">{t('noPhotos')}</span>
        </div>
      )}
      {alert === undefined && (
        <span className="absolute top-2 right-2 inline-flex items-center gap-1 rounded-full bg-info-soft px-2 py-0.5 text-xs font-semibold text-primary shadow-sm">
          <BadgeCheck className="size-3.5" aria-hidden="true" />
          {t('verified')}
        </span>
      )}
      {alert !== undefined && (
        <span
          className={cn(
            'absolute top-2 right-2 rounded-full px-2 py-0.5 text-xs font-semibold shadow-sm',
            alert.isOverdue ? 'bg-destructive-soft text-destructive-text' : 'bg-warning-soft text-warning-text',
          )}
        >
          {alert.text}
        </span>
      )}
      <span className="absolute bottom-2 left-2 leading-none">
        <VehiclePlate plate={plate} city={city} isPublic={isPublic} />
      </span>
      {hasSeveralPhotos && (
        <div className="absolute bottom-1 left-1/2 flex -translate-x-1/2">
          {photoIds.map((dotPhotoId, dotIndex) => {
            return (
              <button
                key={dotPhotoId}
                type="button"
                aria-label={t('photoNumber', { number: dotIndex + 1 })}
                aria-pressed={dotIndex === photoIndex}
                onClick={() => {
                  setPhotoIndex(dotIndex)
                }}
                className="flex size-6 items-center justify-center outline-none focus-visible:ring-2 focus-visible:ring-ring"
              >
                <span className={cn('size-1.5 rounded-full', dotIndex === photoIndex ? 'bg-white' : 'bg-white/60')} />
              </button>
            )
          })}
        </div>
      )}
    </div>
  )
}
