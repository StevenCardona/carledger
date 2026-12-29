'use client'

import { IdCard, ScrollText } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Badge } from '@/shared/components/Badge'
import { DocumentCard } from '@/shared/components/DocumentCard'
import { StatusBadge } from '@/shared/components/Figures/StatusBadge'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import type { PersonDetail, PersonDocument, UploadedDocumentType } from '../models/personDetail'
import { maskDocumentNumber } from '@/shared/utils/maskDocumentNumber'
import { PersonDocumentImagesDialog } from './PersonDocumentImagesDialog'

interface PersonDocumentCardsProps {
  person: PersonDetail
  onUpload: (type: UploadedDocumentType) => void
}

/** "Documentos" of a person (wireframe 07b): the cédula and the licence with its categories and due dates. */
export function PersonDocumentCards({ person, onUpload }: PersonDocumentCardsProps) {
  const t = useTranslations('people.documents')
  const tImages = useTranslations('documentImages')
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
        <DocumentCard
          icon={IdCard}
          title={t('types.IdentityCard')}
          headline={person.documentNumber === null ? t('noNumber') : maskDocumentNumber(person.documentNumber)}
          badge={currentIdentityCard === undefined ? undefined : <Badge tone="success">{t('verified')}</Badge>}
          actions={
            <DocumentButtons
              current={currentIdentityCard}
              onShow={setShownDocument}
              onUpload={() => {
                onUpload('IdentityCard')
              }}
            />
          }
        />
        <DocumentCard
          icon={ScrollText}
          title={t('types.DrivingLicence')}
          help={t('licenceHelp')}
          headline={licenceText === '' ? t('noCategories') : licenceText}
          badge={<StatusBadge status={person.licenceStatus} label={t(`licenceStatus.${person.licenceStatus}`)} />}
          actions={
            <DocumentButtons
              current={currentLicence}
              onShow={setShownDocument}
              onUpload={() => {
                onUpload('DrivingLicence')
              }}
            />
          }
        />
      </div>
      {pastDocuments.length > 0 && (
        <div className="mt-3 rounded-2xl bg-card p-4 shadow-card">
          <h3 className="mb-2 font-semibold">{t('history')}</h3>
          {pastDocuments.map((document) => {
            return (
              <div key={document.documentId} className="flex items-center gap-3 border-t py-2 first-of-type:border-t-0">
                <span className="flex-1 text-caption">
                  {t(`types.${document.type}`)} ·{' '}
                  {tImages('uploadedOn', { date: formatDate(toBusinessDate(document.uploadedAt)) })}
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

interface DocumentButtonsProps {
  /** The photo in use; undefined before the first one. */
  current: PersonDocument | undefined
  onShow: (document: PersonDocument) => void
  onUpload: () => void
}

/** "Ver foto", when there is one, and "Subir foto" or "Subir nueva". */
function DocumentButtons({ current, onShow, onUpload }: DocumentButtonsProps) {
  const t = useTranslations('people.documents')

  return (
    <>
      {current !== undefined && (
        <Button
          type="button"
          size="sm"
          variant="secondary"
          className="flex-1"
          onClick={() => {
            onShow(current)
          }}
        >
          {t('viewPhoto')}
        </Button>
      )}
      <Button type="button" size="sm" variant="secondary" className="flex-1" onClick={onUpload}>
        {current === undefined ? t('upload') : t('uploadNew')}
      </Button>
    </>
  )
}

function findCurrent(documents: PersonDocument[], type: UploadedDocumentType): PersonDocument | undefined {
  return documents.find((document) => {
    return document.type === type && document.isCurrent
  })
}
