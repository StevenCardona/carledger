'use client'

import { FileQuestion } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Skeleton } from '@/components/ui/skeleton'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { readToday } from '@/shared/utils/readToday'
import { useObligations } from '../../hooks/vehicleDetail/useObligations'
import type { Obligation } from '../../models/obligation'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { ObligationCard } from './ObligationCard'
import { ObligationPaymentDialog } from './ObligationPaymentDialog'
import { RegistrationCardCard } from './RegistrationCardCard'

interface DocumentsTabProps {
  vehicle: VehicleDetail
  /** "carro", "moto"… from the catalog, for the subtitle. */
  vehicleTypeName: string
}

/** Documentos (wireframe 06): every legal document that applies, then the registration card. */
export function DocumentsTab({ vehicle, vehicleTypeName }: DocumentsTabProps) {
  const t = useTranslations('vehicleDetail.documents')
  const tService = useTranslations('serviceTypes')
  const apiErrorMessage = useApiErrorMessage()
  const obligationsQuery = useObligations(vehicle.id)
  const [payingObligation, setPayingObligation] = useState<Obligation | null>(null)
  const [today] = useState(readToday)
  const subtitle = t('subtitle', {
    type: vehicleTypeName.toLowerCase(),
    service: tService(vehicle.service).toLowerCase(),
    city: vehicle.municipalityName,
  })

  return (
    <div>
      <div className="mb-3">
        <h2 className="text-h3">{t('title')}</h2>
        <span className="text-caption text-muted-foreground">{subtitle}</span>
      </div>
      {obligationsQuery.isPending && <Skeleton className="h-40 rounded-2xl" />}
      {obligationsQuery.isError && (
        <ErrorState
          message={apiErrorMessage(obligationsQuery.error)}
          onRetry={() => {
            void obligationsQuery.refetch()
          }}
        />
      )}
      {obligationsQuery.data?.length === 0 && (
        <div className="mb-4">
          <EmptyState icon={FileQuestion} title={t('noRulesTitle')} description={t('noRulesDescription')} />
        </div>
      )}
      <div className="grid grid-cols-[repeat(auto-fill,minmax(250px,1fr))] gap-4">
        {obligationsQuery.data?.map((obligation) => {
          return (
            <ObligationCard
              key={obligation.type}
              obligation={obligation}
              today={today}
              onRecordPayment={() => {
                setPayingObligation(obligation)
              }}
            />
          )
        })}
        <RegistrationCardCard vehicleId={vehicle.id} />
      </div>
      {payingObligation !== null && (
        <ObligationPaymentDialog
          vehicle={vehicle}
          obligation={payingObligation}
          onClose={() => {
            setPayingObligation(null)
          }}
        />
      )}
    </div>
  )
}
