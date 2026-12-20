import { UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Perfil: cédula, alert lead days, data policy (FE-02). Placeholder until its spec builds it. */
export function ProfileScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.profile.title')} subtitle={t('pages.profile.subtitle')} />
      <EmptyState
        icon={UserRound}
        title={t('states.comingSoonTitle')}
        description={t('states.comingSoonDescription')}
      />
    </>
  )
}
