import { ChevronRight, CircleHelp, Scale } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'

interface AccountCardProps {
  /** `YYYY-MM-DD` the policy was accepted, already formatted; undefined before onboarding. */
  consentAcceptedOn: string | undefined
  onOpenPolicy: () => void
}

const rowClassName =
  'flex min-h-14 w-full items-center gap-3 rounded-lg px-2 py-2 text-left hover:bg-muted focus-visible:ring-3 focus-visible:ring-ring/50 outline-none'

/** "Cuenta y privacidad": the data policy and the help page. Deleting the account arrives in FE-10. */
export function AccountCard({ consentAcceptedOn, onOpenPolicy }: AccountCardProps) {
  const t = useTranslations('profile')

  return (
    <section className="flex flex-col gap-2 rounded-xl bg-card p-6 shadow-card">
      <h2 className="mb-1 text-h3">{t('accountTitle')}</h2>
      <button type="button" className={rowClassName} onClick={onOpenPolicy}>
        <Scale className="size-5 shrink-0 text-primary" aria-hidden="true" />
        <span className="flex flex-1 flex-col">
          {t('policyRow')}
          {consentAcceptedOn !== undefined && (
            <span className="text-caption text-muted-foreground">
              {t('policyAccepted', { date: consentAcceptedOn })}
            </span>
          )}
        </span>
        <ChevronRight className="size-4 shrink-0 text-muted-foreground" aria-hidden="true" />
      </button>
      <Link href="/help" className={rowClassName}>
        <CircleHelp className="size-5 shrink-0 text-primary" aria-hidden="true" />
        <span className="flex flex-1 flex-col">
          {t('helpRow')}
          <span className="text-caption text-muted-foreground">{t('helpRowHint')}</span>
        </span>
        <ChevronRight className="size-4 shrink-0 text-muted-foreground" aria-hidden="true" />
      </Link>
    </section>
  )
}
