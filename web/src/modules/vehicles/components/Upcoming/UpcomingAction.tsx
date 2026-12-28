'use client'

import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { LoadingDialog } from '@/shared/components/LoadingDialog'
import { QuotaEntryDialog } from '@/shared/components/FixedQuotaCard/QuotaEntryDialog'
import { useQuotaPeriods } from '@/shared/hooks/useQuotaPeriods'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import { readToday } from '@/shared/utils/readToday'
import { useObligations } from '../../hooks/vehicleDetail/useObligations'
import { useVehicle } from '../../hooks/vehicleDetail/useVehicle'
import { MaintenanceDialog } from '../Maintenance/MaintenanceDialog'
import { ObligationPaymentDialog } from '../VehicleDetail/ObligationPaymentDialog'

interface UpcomingActionProps {
  item: UpcomingItem
}

/** The button of a pending item; it opens the same dialog as the vehicle page, already on that item. */
export function UpcomingAction({ item }: UpcomingActionProps) {
  const t = useTranslations('upcoming.actions')
  const [isOpen, setIsOpen] = useState(false)
  const close = () => {
    setIsOpen(false)
  }

  if (item.status === 'UpToDate' || item.status === 'NoData') {
    return null
  }
  if (item.kind === 'Licence') {
    if (item.personId === null) {
      return null
    }
    return (
      <Button asChild variant="secondary" size="sm">
        <Link href={`/people/${item.personId}`}>{t('seeDriver')}</Link>
      </Button>
    )
  }
  if (item.kind === 'UsefulLife' || item.vehicleId === null) {
    return null
  }

  const labels = {
    Obligation: t('registerPayment'),
    Maintenance: t('done'),
    Quota: item.quotaDirection === 'Incoming' ? t('collect') : t('registerPayment'),
  }
  const vehicleId = item.vehicleId

  return (
    <>
      <Button
        type="button"
        variant="secondary"
        size="sm"
        onClick={() => {
          setIsOpen(true)
        }}
      >
        {labels[item.kind]}
      </Button>
      {isOpen && item.kind === 'Obligation' && (
        <ObligationDialogLoader vehicleId={vehicleId} item={item} onClose={close} />
      )}
      {isOpen && item.kind === 'Maintenance' && (
        <MaintenanceDialogLoader vehicleId={vehicleId} maintenanceTypeId={item.maintenanceTypeId} onClose={close} />
      )}
      {isOpen && item.kind === 'Quota' && item.fixedQuotaId !== null && (
        <QuotaDialogLoader
          quotaId={item.fixedQuotaId}
          partyName={item.counterpartyName ?? item.personName ?? ''}
          onClose={close}
        />
      )}
    </>
  )
}

interface ObligationDialogLoaderProps {
  vehicleId: string
  item: UpcomingItem
  onClose: () => void
}

/** "Registrar pago" needs the vehicle and its document, loaded when the button is tapped. */
function ObligationDialogLoader({ vehicleId, item, onClose }: ObligationDialogLoaderProps) {
  const vehicleQuery = useVehicle(vehicleId)
  const obligationsQuery = useObligations(vehicleId)
  const obligation = obligationsQuery.data?.find((candidateObligation) => {
    return candidateObligation.type === item.obligationType
  })

  if (vehicleQuery.data === undefined || obligation === undefined) {
    // The document can also be missing from a list that did load (it changed meanwhile): offer to load again.
    const isError = vehicleQuery.isError || obligationsQuery.isError || obligationsQuery.isSuccess
    return (
      <LoadingDialog
        isError={isError && !vehicleQuery.isFetching && !obligationsQuery.isFetching}
        onRetry={() => {
          void vehicleQuery.refetch()
          void obligationsQuery.refetch()
        }}
        onClose={onClose}
      />
    )
  }
  return <ObligationPaymentDialog vehicle={vehicleQuery.data} obligation={obligation} onClose={onClose} />
}

interface MaintenanceDialogLoaderProps {
  vehicleId: string
  maintenanceTypeId: string | null
  onClose: () => void
}

function MaintenanceDialogLoader({ vehicleId, maintenanceTypeId, onClose }: MaintenanceDialogLoaderProps) {
  const vehicleQuery = useVehicle(vehicleId)

  if (vehicleQuery.data === undefined) {
    return (
      <LoadingDialog
        isError={vehicleQuery.isError}
        onRetry={() => {
          void vehicleQuery.refetch()
        }}
        onClose={onClose}
      />
    )
  }
  return <MaintenanceDialog vehicle={vehicleQuery.data} initialTypeId={maintenanceTypeId} onClose={onClose} />
}

interface QuotaDialogLoaderProps {
  quotaId: string
  partyName: string
  onClose: () => void
}

/** "Cobrar" records a payment of what is owed (Abono). */
function QuotaDialogLoader({ quotaId, partyName, onClose }: QuotaDialogLoaderProps) {
  const [today] = useState(readToday)
  const periodsQuery = useQuotaPeriods(quotaId, today)

  if (periodsQuery.data === undefined) {
    return (
      <LoadingDialog
        isError={periodsQuery.isError}
        onRetry={() => {
          void periodsQuery.refetch()
        }}
        onClose={onClose}
      />
    )
  }
  return (
    <QuotaEntryDialog
      quota={periodsQuery.data.quota}
      partyName={partyName}
      initialType="DebtPayment"
      onClose={onClose}
    />
  )
}
