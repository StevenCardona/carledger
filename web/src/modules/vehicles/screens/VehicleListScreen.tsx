import { CarFront } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Mis vehículos (FE-03). Placeholder until its spec builds it. */
export function VehicleListScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.vehicles.title')} subtitle={t('pages.vehicles.subtitle')} />
      <EmptyState icon={CarFront} title={t('states.comingSoonTitle')} description={t('states.comingSoonDescription')} />
    </>
  )
}
