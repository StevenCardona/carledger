'use client'

import { BadgeCheck, IdCard as IdCardIcon } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import type { IdCardList } from '@/shared/models/idCard'
import { maskDocumentNumber } from '../utils/maskDocumentNumber'

interface IdCardCardProps {
  idCardList: IdCardList | undefined
  isLoading: boolean
  onUpload: () => void
}

/** "Tu cédula" (wireframe 09): the confirmed one with its masked number, earlier ones by date, and the upload button. */
export function IdCardCard({ idCardList, isLoading, onUpload }: IdCardCardProps) {
  const t = useTranslations('idCard')
  const current = idCardList?.current ?? null
  const previousCards = (idCardList?.history ?? []).filter((historyEntry) => {
    return !historyEntry.isCurrent
  })

  return (
    <section className="flex flex-col gap-3 rounded-xl bg-card p-6 shadow-card">
      <header className="flex flex-wrap items-center justify-between gap-2">
        <h2 className="text-h3">{t('title')}</h2>
        {current !== null && (
          <span className="inline-flex items-center gap-1 rounded-full bg-success-soft px-3 py-1 text-caption font-semibold text-success-text">
            <BadgeCheck className="size-4" aria-hidden="true" />
            {t('verified')}
          </span>
        )}
      </header>

      {isLoading && <Skeleton className="h-14 rounded-lg" />}
      {!isLoading && current !== null && (
        <p className="flex items-center gap-3 rounded-lg bg-muted p-3">
          <IdCardIcon className="size-6 shrink-0 text-primary" aria-hidden="true" />
          <span>
            {t('summary', {
              number: maskDocumentNumber(current.documentNumber ?? ''),
              date: formatDate(toBusinessDate(current.uploadedAt)),
            })}
          </span>
        </p>
      )}
      {!isLoading && current === null && <p className="text-muted-foreground">{t('empty')}</p>}

      <p className="text-caption text-muted-foreground">{t('why')}</p>

      {previousCards.length > 0 && (
        <div className="flex flex-col gap-1">
          <h3 className="text-caption font-semibold">{t('historyTitle')}</h3>
          <ul className="flex flex-col gap-1 text-caption text-muted-foreground">
            {previousCards.map((historyEntry) => {
              return (
                <li key={historyEntry.documentId}>
                  {t('historyItem', { date: formatDate(toBusinessDate(historyEntry.uploadedAt)) })}
                </li>
              )
            })}
          </ul>
        </div>
      )}

      <Button variant="outline" size="sm" className="self-start" onClick={onUpload} disabled={isLoading}>
        {current === null ? t('upload') : t('update')}
      </Button>
    </section>
  )
}
