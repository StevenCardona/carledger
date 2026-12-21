import { CarFront } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Agregar vehículo from the registration card photo (FE-03). Placeholder until its spec builds it. */
export function AddVehicleScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.addVehicle.title')} subtitle={t('pages.addVehicle.subtitle')} />
      <EmptyState icon={CarFront} title={t('states.comingSoonTitle')} description={t('states.comingSoonDescription')} />
    </>
  )
}
