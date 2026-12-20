import { CircleHelp } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { EmptyState } from '@/shared/components/EmptyState'
import { PageHeader } from '@/shared/components/PageHeader'

/** Ayuda: questions and what each document is (FE-09). Placeholder until its spec builds it. */
export function HelpScreen() {
  const t = useTranslations()

  return (
    <>
      <PageHeader title={t('pages.help.title')} subtitle={t('pages.help.subtitle')} />
      <EmptyState
        icon={CircleHelp}
        title={t('states.comingSoonTitle')}
        description={t('states.comingSoonDescription')}
      />
    </>
  )
}
