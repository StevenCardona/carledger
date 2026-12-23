'use client'

import { useTranslations } from 'next-intl'
import type { DocumentDifference } from '../models/personDetail'

interface DocumentDifferencesProps {
  differences: DocumentDifference[]
}

/** What the photo says differently from what was typed; the typed value was kept (it never blocks). */
export function DocumentDifferences({ differences }: DocumentDifferencesProps) {
  const t = useTranslations('people.differences')

  return (
    <div className="flex flex-col gap-3 rounded-xl bg-warning-soft p-4 text-warning-text">
      <strong>{t('title')}</strong>
      <p className="text-caption">{t('description')}</p>
      <dl className="grid grid-cols-[auto_1fr] gap-x-3 gap-y-1 text-caption">
        {differences.map((difference) => {
          return (
            <div key={difference.field} className="contents">
              <dt className="font-semibold">{t(`fields.${difference.field}`)}</dt>
              <dd>{t('values', { typed: difference.typedValue ?? '—', read: difference.readValue ?? '—' })}</dd>
            </div>
          )
        })}
      </dl>
    </div>
  )
}
