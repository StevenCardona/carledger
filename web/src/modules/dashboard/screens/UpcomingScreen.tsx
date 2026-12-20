import { Bell } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Pendientes: overdue and soon (FE-09). Placeholder until its spec builds it. */
export function UpcomingScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.upcoming.title')} subtitle={t('pages.upcoming.subtitle')} />
      <EmptyState icon={Bell} title={t('states.comingSoonTitle')} description={t('states.comingSoonDescription')} />
    </>
  )
}
