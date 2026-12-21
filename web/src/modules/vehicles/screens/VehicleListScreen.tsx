'use client'

import { CarFront, Plus } from 'lucide-react'
import Link from 'next/link'
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { ChoiceChips, type ChoiceChipOption } from '@/shared/components/ChoiceChips'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { PageHeader } from '@/shared/components/PageHeader'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { AddVehicleCard } from '../components/AddVehicleCard'
import { VehicleCard } from '../components/VehicleCard'
import { VehicleCreatedDialog } from '../components/VehicleCreatedDialog'
import { useVehicleCatalog } from '../hooks/useVehicleCatalog'
import { useVehicles } from '../hooks/useVehicles'
import type { VehicleCatalog } from '../models/vehicleCatalog'
import type { VehicleListItem } from '../models/vehicleListItem'

const allTypes = 'all'

interface VehicleListScreenProps {
  /** The vehicle just saved from Agregar vehículo: its "¡Listo!" dialog opens over the list. */
  createdVehicleId: string | null
}

/** Mis vehículos (wireframe 04): the user's vehicles, filtered by type in the server. */
export function VehicleListScreen({ createdVehicleId }: VehicleListScreenProps) {
  const t = useTranslations()
  const apiErrorMessage = useApiErrorMessage()
  const [selectedType, setSelectedType] = useState<string>(allTypes)
  const typeFilter = selectedType === allTypes ? null : selectedType
  const allVehiclesQuery = useVehicles(null)
  const vehiclesQuery = useVehicles(typeFilter)
  const catalogQuery = useVehicleCatalog()
  const router = useRouter()

  const addButton = (
    <Button asChild>
      <Link href="/vehicles/new">
        <Plus aria-hidden="true" />
        {t('vehicles.add')}
      </Link>
    </Button>
  )

  if (vehiclesQuery.isPending || catalogQuery.isPending) {
    return (
      <>
        <PageHeader title={t('pages.vehicles.title')} subtitle={t('pages.vehicles.subtitle')} actions={addButton} />
        <LoadingState />
      </>
    )
  }

  if (vehiclesQuery.isError || catalogQuery.isError) {
    const error = vehiclesQuery.error ?? catalogQuery.error
    return (
      <>
        <PageHeader title={t('pages.vehicles.title')} subtitle={t('pages.vehicles.subtitle')} actions={addButton} />
        <ErrorState
          message={apiErrorMessage(error)}
          onRetry={() => {
            void vehiclesQuery.refetch()
            void catalogQuery.refetch()
          }}
        />
      </>
    )
  }

  const vehicles = vehiclesQuery.data.pages.flatMap((page) => {
    return page.items
  })
  const firstPage = allVehiclesQuery.data?.pages[0]
  const totalCount = firstPage?.total ?? vehiclesQuery.data.pages[0].total
  const typeOptions = buildTypeOptions(
    firstPage?.items ?? [],
    catalogQuery.data,
    t('vehicles.all', { count: totalCount }),
  )
  const createdVehicle = allVehiclesQuery.data?.pages[0].items.find((vehicle) => {
    return vehicle.id === createdVehicleId
  })
  const createdDialog = createdVehicle !== undefined && (
    <VehicleCreatedDialog
      vehicle={createdVehicle}
      onAddAnother={() => {
        router.push('/vehicles/new')
      }}
      onClose={() => {
        router.replace('/vehicles')
      }}
    />
  )
  const title = totalCount > 0 ? t('vehicles.count', { count: totalCount }) : t('pages.vehicles.title')

  if (totalCount === 0) {
    return (
      <>
        <PageHeader title={title} subtitle={t('pages.vehicles.subtitle')} />
        <EmptyState
          icon={CarFront}
          title={t('vehicles.emptyTitle')}
          description={t('vehicles.emptyDescription')}
          action={addButton}
        />
      </>
    )
  }

  return (
    <>
      <PageHeader title={title} subtitle={t('pages.vehicles.subtitle')} actions={addButton} />
      {typeOptions.length > 2 && (
        <div className="mt-6">
          <span id="vehicle-type-filter" className="sr-only">
            {t('vehicles.filterLabel')}
          </span>
          <ChoiceChips
            labelledBy="vehicle-type-filter"
            value={selectedType}
            options={typeOptions}
            onChange={setSelectedType}
          />
        </div>
      )}
      {vehicles.length === 0 && (
        <div className="mt-6">
          <EmptyState
            icon={CarFront}
            title={t('vehicles.emptyTypeTitle')}
            description={t('vehicles.emptyTypeDescription')}
          />
        </div>
      )}
      {vehicles.length > 0 && (
        <div className="mt-6 grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
          {vehicles.map((vehicle) => {
            return (
              <VehicleCard
                key={vehicle.id}
                vehicle={vehicle}
                modalityName={findModalityName(catalogQuery.data, vehicle.modality)}
              />
            )
          })}
          <AddVehicleCard />
        </div>
      )}
      {createdDialog}
      {vehiclesQuery.hasNextPage && (
        <div className="mt-6 flex justify-center">
          <Button
            variant="outline"
            disabled={vehiclesQuery.isFetchingNextPage}
            onClick={() => {
              void vehiclesQuery.fetchNextPage()
            }}
          >
            {t('vehicles.loadMore')}
          </Button>
        </div>
      )}
    </>
  )
}

/** "Todos" plus the types the user has, in catalog order. */
function buildTypeOptions(
  vehicles: VehicleListItem[],
  vehicleCatalog: VehicleCatalog,
  allLabel: string,
): ChoiceChipOption<string>[] {
  const ownedTypes = new Set(
    vehicles.map((vehicle) => {
      return vehicle.type
    }),
  )
  const typeOptions = vehicleCatalog.types
    .filter((type) => {
      return ownedTypes.has(type.code)
    })
    .map((type) => {
      return { value: type.code, label: type.name }
    })
  return [{ value: allTypes, label: allLabel }, ...typeOptions]
}

function findModalityName(vehicleCatalog: VehicleCatalog, modalityCode: string): string {
  const modality = vehicleCatalog.modalities.find((entry) => {
    return entry.code === modalityCode
  })
  return modality?.name ?? modalityCode
}
