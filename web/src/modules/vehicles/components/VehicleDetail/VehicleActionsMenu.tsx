'use client'

import { Camera, FileText, Gauge, MoreHorizontal, Pencil } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'

interface VehicleActionsMenuProps {
  vehicleId: string
  onEdit: () => void
  onUpdateKm: () => void
  onEditPhotos: () => void
}

/** The "⋯" of the vehicle page: edit data, update the km, photos and a new card. */
export function VehicleActionsMenu({ vehicleId, onEdit, onUpdateKm, onEditPhotos }: VehicleActionsMenuProps) {
  const t = useTranslations('vehicleDetail.menu')

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant="ghost" size="icon" aria-label={t('label')}>
          <MoreHorizontal aria-hidden="true" />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent align="end" className="min-w-56">
        <DropdownMenuItem onSelect={onEdit}>
          <Pencil aria-hidden="true" />
          {t('edit')}
        </DropdownMenuItem>
        <DropdownMenuItem onSelect={onUpdateKm}>
          <Gauge aria-hidden="true" />
          {t('odometer')}
        </DropdownMenuItem>
        <DropdownMenuItem onSelect={onEditPhotos}>
          <Camera aria-hidden="true" />
          {t('photos')}
        </DropdownMenuItem>
        <DropdownMenuSeparator />
        <DropdownMenuItem asChild>
          <Link href={`/vehicles/${vehicleId}/card`}>
            <FileText aria-hidden="true" />
            {t('newCard')}
          </Link>
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  )
}
