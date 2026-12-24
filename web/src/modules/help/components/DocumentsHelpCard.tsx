'use client'

import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { useObligationHelp } from '../hooks/useObligationHelp'
import { groupObligationHelp } from '../utils/groupObligationHelp'
import { HelpItem } from './HelpItem'

/** "¿Qué es cada documento?": the texts of the rules in force, with their source. */
export function DocumentsHelpCard() {
  const t = useTranslations('help.documents')
  const tObligation = useTranslations('obligationTypes')
  const helpQuery = useObligationHelp()
  const groups = helpQuery.data === undefined ? [] : groupObligationHelp(helpQuery.data)

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <h2 className="mb-2 text-h3">{t('title')}</h2>
      {helpQuery.isPending && <Skeleton className="h-48" />}
      {helpQuery.isError && <p className="text-caption text-muted-foreground">{t('error')}</p>}
      {groups.map((group, groupIndex) => {
        return (
          <HelpItem key={group.type} category="legal" question={tObligation(group.type)} isOpen={groupIndex === 0}>
            {group.rules.map((rule) => {
              return (
                <div key={rule.ruleId} className="mb-2 last:mb-0">
                  {group.rules.length > 1 && rule.jurisdictionName !== null && (
                    <strong className="block text-foreground">{rule.jurisdictionName}</strong>
                  )}
                  <p>{rule.help}</p>
                  <p className="mt-1 text-caption">
                    {t('source')} {rule.sourceUrl === null && rule.source}
                    {rule.sourceUrl !== null && (
                      <a href={rule.sourceUrl} target="_blank" rel="noreferrer" className="text-primary underline">
                        {rule.source}
                      </a>
                    )}
                  </p>
                </div>
              )
            })}
          </HelpItem>
        )
      })}
      {helpQuery.data !== undefined && (
        <HelpItem category="legal" question={t('cardTitle')}>
          <p>{t('cardAnswer')}</p>
        </HelpItem>
      )}
      <p className="mt-3 text-caption text-muted-foreground">{t('foot')}</p>
    </section>
  )
}
