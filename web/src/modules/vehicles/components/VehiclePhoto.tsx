'use client'

import { BadgeCheck, CarFront } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import { useVehiclePhoto } from '@/shared/hooks/useVehiclePhoto'
import { PhotoImage } from '@/shared/components/PhotoImage'
import { Badge } from '@/shared/components/Badge'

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
      {photoId !== null && photoQuery.isPending && <Skeleton className="size-full rounded-none" />}
      {photoId === null && (
        <div className="flex size-full items-center justify-center text-muted-foreground">
          <CarFront className="size-10" aria-hidden="true" />
          <span className="sr-only">{t('noPhotos')}</span>
        </div>
      )}
      {alert === undefined && (
        <Badge tone="success" icon={BadgeCheck} className="absolute top-2 right-2 shadow-sm">
          {t('verified')}
        </Badge>
      )}
      {alert !== undefined && (
        <Badge
          tone={alert.isOverdue ? 'destructive' : 'warning'}
          className="absolute top-2 right-2 max-w-[calc(100%-1rem)] whitespace-normal shadow-sm"
        >
          {alert.text}
        </Badge>
      )}
      <span className="pointer-events-none absolute bottom-2 left-2 z-10 leading-none">
        <VehiclePlate plate={plate} city={city} isPublic={isPublic} />
      </span>
      {hasSeveralPhotos && (
        <>
          <button
            type="button"
            aria-label={t('previousPhoto')}
            onClick={() => {
              setPhotoIndex((photoIndex - 1 + photoIds.length) % photoIds.length)
            }}
            className="absolute inset-y-0 left-0 z-10 w-1/2 outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
          />
          <button
            type="button"
            aria-label={t('nextPhoto')}
            onClick={() => {
              setPhotoIndex((photoIndex + 1) % photoIds.length)
            }}
            className="absolute inset-y-0 right-0 z-10 w-1/2 outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-inset"
          />
          <div
            className="pointer-events-none absolute bottom-2 left-1/2 flex -translate-x-1/2 gap-1.5"
            aria-hidden="true"
          >
            {photoIds.map((dotPhotoId, dotIndex) => {
              return (
                <span
                  key={dotPhotoId}
                  className={cn('size-1.5 rounded-full', dotIndex === photoIndex ? 'bg-white' : 'bg-white/60')}
                />
              )
            })}
          </div>
        </>
      )}
    </div>
  )
}
