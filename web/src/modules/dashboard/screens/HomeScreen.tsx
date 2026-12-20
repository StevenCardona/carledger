import { House } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Inicio: the month of every vehicle (FE-09). Placeholder until its spec builds it. */
export function HomeScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.home.title')} subtitle={t('pages.home.subtitle')} />
      <EmptyState icon={House} title={t('states.comingSoonTitle')} description={t('states.comingSoonDescription')} />
    </>
  )
}
