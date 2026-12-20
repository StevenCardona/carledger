import { Users } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Conductores (FE-06). Placeholder until its spec builds it. */
export function PeopleListScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.people.title')} subtitle={t('pages.people.subtitle')} />
      <EmptyState icon={Users} title={t('states.comingSoonTitle')} description={t('states.comingSoonDescription')} />
    </>
  )
}
