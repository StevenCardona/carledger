'use client'

import { useTranslations } from 'next-intl'
import { DocumentImagesDialog } from '@/shared/components/DocumentImagesDialog'
import { useVehicleDocumentImage } from '../../hooks/vehicleDetail/useVehicleDocumentImage'
import type { VehicleDocument } from '../../models/vehicleDocument'

interface CardImagesDialogProps {
  vehicleId: string
  document: VehicleDocument
  onClose: () => void
}

/** Front and back of one registration card, loaded with the token only while the dialog is open. */
export function CardImagesDialog({ vehicleId, document, onClose }: CardImagesDialogProps) {
  const t = useTranslations('vehicleDetail.card')
  const frontQuery = useVehicleDocumentImage(vehicleId, document.documentId, 'front')
  const backQuery = useVehicleDocumentImage(vehicleId, document.documentId, 'back')

  return (
    <DocumentImagesDialog
      title={t('title')}
      uploadedAt={document.uploadedAt}
      front={frontQuery}
      back={backQuery}
      onClose={onClose}
    />
  )
}
