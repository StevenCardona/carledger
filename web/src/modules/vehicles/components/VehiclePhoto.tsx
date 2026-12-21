'use client'

import { CarFront, ChevronLeft, ChevronRight } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { useVehiclePhoto } from '../hooks/useVehiclePhoto'
import { PhotoImage } from './PhotoImage'

interface VehiclePhotoProps {
  vehicleId: string
  /** Cover first. */
  photoIds: string[]
  vehicleName: string
}

/** The photos of a vehicle card, with arrows when there are several; "Sin fotos todavía" when there is none. */
export function VehiclePhoto({ vehicleId, photoIds, vehicleName }: VehiclePhotoProps) {
  const t = useTranslations('vehicles')
  const [photoIndex, setPhotoIndex] = useState(0)
  const photoId = photoIds.length > 0 ? photoIds[photoIndex] : null
  const photoQuery = useVehiclePhoto(vehicleId, photoId ?? null)
  const hasSeveralPhotos = photoIds.length > 1

  const showPreviousPhoto = () => {
    const previousIndex = (photoIndex - 1 + photoIds.length) % photoIds.length
    setPhotoIndex(previousIndex)
  }

  const showNextPhoto = () => {
    const nextIndex = (photoIndex + 1) % photoIds.length
    setPhotoIndex(nextIndex)
  }

  return (
    <div className="relative aspect-video overflow-hidden rounded-t-xl bg-muted">
      {photoQuery.data !== undefined && (
        <PhotoImage photo={photoQuery.data} alt={t('photoAlt', { vehicle: vehicleName })} />
      )}
      {photoId === null && (
        <div className="flex size-full flex-col items-center justify-center gap-2 text-muted-foreground">
          <CarFront className="size-10 text-border" aria-hidden="true" />
          <span className="text-caption">{t('noPhotos')}</span>
        </div>
      )}
      {hasSeveralPhotos && (
        <>
          <button
            type="button"
            onClick={showPreviousPhoto}
            aria-label={t('previousPhoto')}
            className="absolute top-1/2 left-1 flex size-11 -translate-y-1/2 items-center justify-center rounded-full text-white outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
          >
            <span className="flex size-8 items-center justify-center rounded-full bg-black/40">
              <ChevronLeft className="size-5" aria-hidden="true" />
            </span>
          </button>
          <button
            type="button"
            onClick={showNextPhoto}
            aria-label={t('nextPhoto')}
            className="absolute top-1/2 right-1 flex size-11 -translate-y-1/2 items-center justify-center rounded-full text-white outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
          >
            <span className="flex size-8 items-center justify-center rounded-full bg-black/40">
              <ChevronRight className="size-5" aria-hidden="true" />
            </span>
          </button>
        </>
      )}
    </div>
  )
}
