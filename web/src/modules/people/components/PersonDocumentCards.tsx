'use client'

import { IdCard, ScrollText } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { cn } from '@/lib/utils'
import { HelpTip } from '@/shared/components/HelpTip'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import type { PersonDetail, PersonDocument, UploadedDocumentType } from '../models/personDetail'
import { maskDocumentNumber } from '../utils/maskDocumentNumber'
import { PersonDocumentImagesDialog } from './PersonDocumentImagesDialog'

interface PersonDocumentCardsProps {
  person: PersonDetail
  onUpload: (type: UploadedDocumentType) => void
}

const licenceColours = {
  Overdue: 'bg-destructive-soft text-destructive-text',
  DueSoon: 'bg-warning-soft text-warning-text',
  UpToDate: 'bg-success-soft text-success-text',
  NoData: 'bg-muted text-muted-foreground',
}

/** "Documentos" of a person (wireframe 07b): the cédula and the licence with its categories and due dates. */
export function PersonDocumentCards({ person, onUpload }: PersonDocumentCardsProps) {
  const t = useTranslations('people.documents')
  const [shownDocument, setShownDocument] = useState<PersonDocument | null>(null)
  const currentIdentityCard = findCurrent(person.documents, 'IdentityCard')
  const currentLicence = findCurrent(person.documents, 'DrivingLicence')
  const pastDocuments = person.documents.filter((document) => {
    return !document.isCurrent
  })
  const licenceText = person.licenceCategories
    .map((licenceCategory) => {
      if (licenceCategory.expiryDate === null) {
        return licenceCategory.category
      }
      return t('categoryUntil', { category: licenceCategory.category, date: formatDate(licenceCategory.expiryDate) })
    })
    .join(' · ')

  return (
    <section>
      <div className="mb-3">
        <h2 className="text-h3">{t('title')}</h2>
        <span className="text-caption text-muted-foreground">
          {t('subtitle', { name: person.fullName.split(' ')[0] })}
        </span>
      </div>
      <div className="grid grid-cols-[repeat(auto-fill,minmax(250px,1fr))] gap-4">
        <section className="flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card">
          <div className="flex items-center gap-2.5">
            <span className="flex size-9 shrink-0 items-center justify-center rounded-full bg-primary-soft text-primary">
              <IdCard className="size-4" aria-hidden="true" />
            </span>
            <h3 className="text-[1.1rem] font-bold">{t('types.IdentityCard')}</h3>
          </div>
          <div className="flex flex-wrap items-center justify-between gap-2">
            <span className="font-semibold">
              {person.documentNumber === null ? t('noNumber') : maskDocumentNumber(person.documentNumber)}
            </span>
            {currentIdentityCard !== undefined && (
              <span className="rounded-full bg-success-soft px-2.5 py-0.5 text-caption font-semibold text-success-text">
                {t('verified')}
              </span>
            )}
          </div>
          <div className="mt-auto flex gap-2">
            {currentIdentityCard !== undefined && (
              <Button
                type="button"
                size="sm"
                variant="secondary"
                className="flex-1"
                onClick={() => {
                  setShownDocument(currentIdentityCard)
                }}
              >
                {t('viewPhoto')}
              </Button>
            )}
            <Button
              type="button"
              size="sm"
              variant="secondary"
              className="flex-1"
              onClick={() => {
                onUpload('IdentityCard')
              }}
            >
              {currentIdentityCard === undefined ? t('upload') : t('uploadNew')}
            </Button>
          </div>
        </section>
        <section className="flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card">
          <div className="flex items-center gap-2.5">
            <span className="flex size-9 shrink-0 items-center justify-center rounded-full bg-primary-soft text-primary">
              <ScrollText className="size-4" aria-hidden="true" />
            </span>
            <h3 className="text-[1.1rem] font-bold">{t('types.DrivingLicence')}</h3>
            <HelpTip text={t('licenceHelp')} topic={t('types.DrivingLicence')} />
          </div>
          <div className="flex flex-wrap items-center justify-between gap-2">
            <span className="font-semibold">{licenceText === '' ? t('noCategories') : licenceText}</span>
            <span
              className={cn(
                'rounded-full px-2.5 py-0.5 text-caption font-semibold whitespace-nowrap',
                licenceColours[person.licenceStatus],
              )}
            >
              {t(`licenceStatus.${person.licenceStatus}`)}
            </span>
          </div>
          <div className="mt-auto flex gap-2">
            {currentLicence !== undefined && (
              <Button
                type="button"
                size="sm"
                variant="secondary"
                className="flex-1"
                onClick={() => {
                  setShownDocument(currentLicence)
                }}
              >
                {t('viewPhoto')}
              </Button>
            )}
            <Button
              type="button"
              size="sm"
              variant="secondary"
              className="flex-1"
              onClick={() => {
                onUpload('DrivingLicence')
              }}
            >
              {currentLicence === undefined ? t('upload') : t('uploadNew')}
            </Button>
          </div>
        </section>
      </div>
      {pastDocuments.length > 0 && (
        <div className="mt-3 rounded-2xl bg-card p-4 shadow-card">
          <h3 className="mb-2 font-semibold">{t('history')}</h3>
          {pastDocuments.map((document) => {
            return (
              <div key={document.documentId} className="flex items-center gap-3 border-t py-2 first-of-type:border-t-0">
                <span className="flex-1 text-caption">
                  {t(`types.${document.type}`)} ·{' '}
                  {t('uploadedOn', { date: formatDate(toBusinessDate(document.uploadedAt)) })}
                </span>
                <Button
                  type="button"
                  size="sm"
                  variant="ghost"
                  onClick={() => {
                    setShownDocument(document)
                  }}
                >
                  {t('viewPhoto')}
                </Button>
              </div>
            )
          })}
        </div>
      )}
      {shownDocument !== null && (
        <PersonDocumentImagesDialog
          personId={person.id}
          document={shownDocument}
          onClose={() => {
            setShownDocument(null)
          }}
        />
      )}
    </section>
  )
}

function findCurrent(documents: PersonDocument[], type: UploadedDocumentType): PersonDocument | undefined {
  return documents.find((document) => {
    return document.type === type && document.isCurrent
  })
}
