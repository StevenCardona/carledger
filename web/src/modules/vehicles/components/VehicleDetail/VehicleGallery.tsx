'use client'

import { Camera, CarFront, ChevronLeft, ChevronRight } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'
import { useVehiclePhoto } from '@/shared/hooks/useVehiclePhoto'
import { PhotoImage } from '@/shared/components/PhotoImage'

interface VehicleGalleryProps {
  vehicleId: string
  /** Cover first. */
  photoIds: string[]
  vehicleName: string
  onEditPhotos: () => void
}

/** The big photo with arrows, "Editar fotos" on it and the thumbnails below (wireframe 06 §2). */
export function VehicleGallery({ vehicleId, photoIds, vehicleName, onEditPhotos }: VehicleGalleryProps) {
  const t = useTranslations()
  const [selectedIndex, setSelectedIndex] = useState(0)
  const photoIndex = selectedIndex < photoIds.length ? selectedIndex : 0
  const photoId = photoIds[photoIndex] ?? null
  const photoQuery = useVehiclePhoto(vehicleId, photoId)
  const hasSeveralPhotos = photoIds.length > 1

  const showPhoto = (step: number) => {
    const nextIndex = (photoIndex + step + photoIds.length) % photoIds.length
    setSelectedIndex(nextIndex)
  }

  if (photoId === null) {
    return (
      <div className="flex min-h-56 flex-col items-center justify-center gap-3 rounded-2xl bg-gradient-to-br from-border to-background p-6 text-muted-foreground lg:min-h-80">
        <CarFront className="size-12" aria-hidden="true" />
        <p>{t('vehicles.noPhotos')}</p>
        <Button type="button" variant="outline" onClick={onEditPhotos}>
          <Camera aria-hidden="true" />
          {t('vehicleDetail.gallery.addPhotos')}
        </Button>
      </div>
    )
  }

  return (
    <div className="flex flex-col gap-2">
      <div className="relative min-h-56 flex-1 overflow-hidden rounded-2xl bg-gradient-to-br from-border to-background lg:min-h-80">
        {photoQuery.isPending && <Skeleton className="absolute inset-0 rounded-none" />}
        {photoQuery.data !== undefined && (
          <div className="absolute inset-0">
            <PhotoImage photo={photoQuery.data} alt={t('vehicles.photoAlt', { vehicle: vehicleName })} />
          </div>
        )}
        {hasSeveralPhotos && (
          <>
            <button
              type="button"
              aria-label={t('vehicleDetail.gallery.previous')}
              onClick={() => {
                showPhoto(-1)
              }}
              className="absolute top-1/2 left-2 flex size-10 -translate-y-1/2 items-center justify-center rounded-full bg-card/90 shadow-card outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
            >
              <ChevronLeft className="size-5" aria-hidden="true" />
            </button>
            <button
              type="button"
              aria-label={t('vehicleDetail.gallery.next')}
              onClick={() => {
                showPhoto(1)
              }}
              className="absolute top-1/2 right-2 flex size-10 -translate-y-1/2 items-center justify-center rounded-full bg-card/90 shadow-card outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
            >
              <ChevronRight className="size-5" aria-hidden="true" />
            </button>
          </>
        )}
        <Button
          type="button"
          size="sm"
          variant="secondary"
          onClick={onEditPhotos}
          className="absolute right-3 bottom-3 bg-card/95 shadow-card"
        >
          <Camera aria-hidden="true" />
          {t('vehicleDetail.gallery.editPhotos')}
        </Button>
      </div>
      {hasSeveralPhotos && (
        <div className="flex gap-2 overflow-x-auto pt-0.5">
          {photoIds.map((thumbnailPhotoId, thumbnailIndex) => {
            return (
              <GalleryThumbnail
                key={thumbnailPhotoId}
                vehicleId={vehicleId}
                photoId={thumbnailPhotoId}
                label={t('vehicles.photoNumber', { number: thumbnailIndex + 1 })}
                isSelected={thumbnailIndex === photoIndex}
                onSelect={() => {
                  setSelectedIndex(thumbnailIndex)
                }}
              />
            )
          })}
        </div>
      )}
    </div>
  )
}

interface GalleryThumbnailProps {
  vehicleId: string
  photoId: string
  label: string
  isSelected: boolean
  onSelect: () => void
}

function GalleryThumbnail({ vehicleId, photoId, label, isSelected, onSelect }: GalleryThumbnailProps) {
  const photoQuery = useVehiclePhoto(vehicleId, photoId)

  return (
    <button
      type="button"
      aria-label={label}
      aria-pressed={isSelected}
      onClick={onSelect}
      className={cn(
        'h-16 w-24 shrink-0 overflow-hidden rounded-lg bg-muted outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
        isSelected ? 'ring-2 ring-primary' : 'opacity-80 hover:opacity-100',
      )}
    >
      {photoQuery.data !== undefined && <PhotoImage photo={photoQuery.data} alt="" />}
    </button>
  )
}
