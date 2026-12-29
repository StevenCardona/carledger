'use client'

import { CarFront } from 'lucide-react'
import { cn } from '@/lib/utils'
import { useVehiclePhoto } from '@/shared/hooks/useVehiclePhoto'
import { PhotoImage } from './PhotoImage'

interface VehicleThumbnailProps {
  vehicleId: string
  coverPhotoId: string | null
  /** The size, e.g. `size-14`. */
  className: string
}

/** The small cover photo of a vehicle in a list; a car icon while it loads or when it has none. */
export function VehicleThumbnail({ vehicleId, coverPhotoId, className }: VehicleThumbnailProps) {
  const photoQuery = useVehiclePhoto(vehicleId, coverPhotoId)

  return (
    <span
      className={cn(
        'flex shrink-0 items-center justify-center overflow-hidden rounded-lg bg-muted text-muted-foreground',
        className,
      )}
    >
      {photoQuery.data === undefined && <CarFront className="size-5" aria-hidden="true" />}
      {photoQuery.data !== undefined && <PhotoImage photo={photoQuery.data} alt="" />}
    </span>
  )
}
