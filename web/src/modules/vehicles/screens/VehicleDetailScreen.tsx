'use client'

import { CalendarClock, CarFront, Wrench } from 'lucide-react'
import Link from 'next/link'
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { ApiError } from '@/shared/api/ApiError'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { VehicleCreatedDialog } from '../components/VehicleCreatedDialog'
import { DetailTabs, type DetailTab } from '../components/VehicleDetail/DetailTabs'
import { DocumentsTab } from '../components/VehicleDetail/DocumentsTab'
import { EditVehicleDialog } from '../components/VehicleDetail/EditVehicleDialog'
import { HistoryTab } from '../components/VehicleDetail/HistoryTab'
import { OdometerDialog } from '../components/VehicleDetail/OdometerDialog'
import { PhotosDialog } from '../components/VehicleDetail/PhotosDialog'
import { SummaryTab } from '../components/VehicleDetail/SummaryTab'
import { VehicleGallery } from '../components/VehicleDetail/VehicleGallery'
import { VehicleIdentityCard } from '../components/VehicleDetail/VehicleIdentityCard'
import { VehicleMonthCard } from '../components/VehicleDetail/VehicleMonthCard'
import { useVehicle } from '../hooks/vehicleDetail/useVehicle'
import { useVehicleSummary } from '../hooks/vehicleDetail/useVehicleSummary'
import { useVehicleCatalog } from '../hooks/useVehicleCatalog'

interface VehicleDetailScreenProps {
  vehicleId: string
  /** Just saved in Agregar vehículo: the "¡Listo!" dialog opens over the page. */
  isJustCreated: boolean
}

type OpenDialog = 'edit' | 'odometer' | 'photos' | null

/** The vehicle page (wireframe 06): identity, photos and the month, then the tabs. */
export function VehicleDetailScreen({ vehicleId, isJustCreated }: VehicleDetailScreenProps) {
  const t = useTranslations('vehicleDetail')
  const apiErrorMessage = useApiErrorMessage()
  const vehicleQuery = useVehicle(vehicleId)
  const summaryQuery = useVehicleSummary(vehicleId)
  const catalogQuery = useVehicleCatalog()
  const [activeTab, setActiveTab] = useState<DetailTab>('summary')
  const [openDialog, setOpenDialog] = useState<OpenDialog>(null)
  const router = useRouter()

  const closeDialog = () => {
    setOpenDialog(null)
  }

  if (vehicleQuery.isPending || catalogQuery.isPending) {
    return <LoadingState cardCount={2} />
  }

  if (vehicleQuery.isError && vehicleQuery.error instanceof ApiError && vehicleQuery.error.status === 404) {
    return (
      <EmptyState
        icon={CarFront}
        title={t('notFoundTitle')}
        description={t('notFoundDescription')}
        action={
          <Button asChild>
            <Link href="/vehicles">{t('back')}</Link>
          </Button>
        }
      />
    )
  }

  if (vehicleQuery.isError || catalogQuery.isError) {
    const error = vehicleQuery.error ?? catalogQuery.error
    return (
      <ErrorState
        message={apiErrorMessage(error)}
        onRetry={() => {
          void vehicleQuery.refetch()
          void catalogQuery.refetch()
        }}
      />
    )
  }

  const vehicle = vehicleQuery.data
  const vehicleCatalog = catalogQuery.data
  const modality = vehicleCatalog.modalities.find((entry) => {
    return entry.code === vehicle.modality
  })
  const vehicleType = vehicleCatalog.types.find((entry) => {
    return entry.code === vehicle.type
  })
  const photoIds = orderCoverFirst(vehicle.photoIds, vehicle.coverPhotoId)
  const openEdit = () => {
    setOpenDialog('edit')
  }
  const openPhotos = () => {
    setOpenDialog('photos')
  }

  return (
    <div className="flex flex-col gap-4">
      <VehicleIdentityCard
        vehicle={vehicle}
        modalityName={modality?.name ?? vehicle.modality ?? '—'}
        onEdit={openEdit}
        onUpdateKm={() => {
          setOpenDialog('odometer')
        }}
        onEditPhotos={openPhotos}
      />
      <div className="grid items-stretch gap-4 min-[1100px]:grid-cols-[minmax(0,1.15fr)_minmax(0,1fr)]">
        <VehicleGallery
          vehicleId={vehicle.id}
          photoIds={photoIds}
          vehicleName={`${vehicle.makeName} ${vehicle.lineName}`}
          onEditPhotos={openPhotos}
        />
        <VehicleMonthCard summary={summaryQuery.data} fuel={vehicle.fuel} />
      </div>
      <div>
        <DetailTabs activeTab={activeTab} onChange={setActiveTab} />
        <div
          role="tabpanel"
          id={`vehicle-panel-${activeTab}`}
          aria-labelledby={`vehicle-tab-${activeTab}`}
          className="pt-4"
        >
          {activeTab === 'summary' && (
            <SummaryTab
              vehicle={vehicle}
              summary={summaryQuery.data}
              onShowHistory={() => {
                setActiveTab('history')
              }}
              onEdit={openEdit}
            />
          )}
          {activeTab === 'history' && <HistoryTab vehicleId={vehicle.id} summary={summaryQuery.data} />}
          {activeTab === 'quotas' && (
            <EmptyState
              icon={CalendarClock}
              title={t('comingSoon.quotasTitle')}
              description={t('comingSoon.quotasDescription')}
            />
          )}
          {activeTab === 'maintenance' && (
            <EmptyState
              icon={Wrench}
              title={t('comingSoon.maintenanceTitle')}
              description={t('comingSoon.maintenanceDescription')}
            />
          )}
          {activeTab === 'documents' && <DocumentsTab vehicle={vehicle} vehicleTypeName={vehicleType?.name ?? ''} />}
        </div>
      </div>
      {openDialog === 'edit' && (
        <EditVehicleDialog vehicle={vehicle} vehicleCatalog={vehicleCatalog} onClose={closeDialog} />
      )}
      {openDialog === 'odometer' && <OdometerDialog vehicle={vehicle} onClose={closeDialog} />}
      {openDialog === 'photos' && <PhotosDialog vehicle={vehicle} onClose={closeDialog} />}
      {isJustCreated && (
        <VehicleCreatedDialog
          vehicle={vehicle}
          onAddAnother={() => {
            router.push('/vehicles/new')
          }}
          onClose={() => {
            router.replace(`/vehicles/${vehicle.id}`)
          }}
        />
      )}
    </div>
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
