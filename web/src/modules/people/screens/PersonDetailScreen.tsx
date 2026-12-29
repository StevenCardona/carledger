'use client'

import { ArrowLeft, MoreHorizontal, Pencil, Upload, UserCheck, UserRound, UserX } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { ApiError } from '@/shared/api/ApiError'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { cn } from '@/lib/utils'
import { formatDate } from '@/shared/utils/formatDate'
import { PersonAvatar } from '../components/PersonAvatar'
import { PersonDocumentCards } from '../components/PersonDocumentCards'
import { PersonDocumentDialog } from '../components/PersonDocumentDialog'
import { PersonFormDialog } from '../components/PersonFormDialog'
import { PersonMetrics } from '../components/PersonMetrics'
import { PersonVehiclesCard } from '../components/PersonVehiclesCard'
import { PersonQuotaSection } from '../components/PersonQuotaSection'
import { usePerson } from '../hooks/usePerson'
import { usePersonSummary } from '../hooks/usePersonSummary'
import { useSetPersonStatus } from '../hooks/useSetPersonStatus'
import type { UploadedDocumentType } from '../models/personDetail'
import { findFirstAssignmentDate } from '../utils/splitAssignments'

interface PersonDetailScreenProps {
  personId: string
}

/** A person's page (D-43): who they are, what they deliver, their documents and, beside, the vehicles they drive. */
export function PersonDetailScreen({ personId }: PersonDetailScreenProps) {
  const t = useTranslations('people')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const personQuery = usePerson(personId)
  const summaryQuery = usePersonSummary(personId)
  const statusMutation = useSetPersonStatus(personId)
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [uploadType, setUploadType] = useState<UploadedDocumentType | null>(null)

  if (personQuery.isPending) {
    return <LoadingState cardCount={2} />
  }

  if (personQuery.isError && personQuery.error instanceof ApiError && personQuery.error.status === 404) {
    return (
      <EmptyState
        icon={UserRound}
        title={t('notFoundTitle')}
        description={t('notFoundDescription')}
        action={
          <Button asChild>
            <Link href="/people">{t('back')}</Link>
          </Button>
        }
      />
    )
  }

  if (personQuery.isError) {
    return (
      <ErrorState
        message={apiErrorMessage(personQuery.error)}
        onRetry={() => {
          void personQuery.refetch()
        }}
      />
    )
  }

  const person = personQuery.data
  const summary = summaryQuery.data
  const hasQuotas = summary !== undefined && summary.quotas.length > 0
  const isActive = person.status === 'Active'
  const firstDate = findFirstAssignmentDate(person.assignments)
  const captionParts = [t(`roles.${person.role}`)]
  if (person.phone !== null) {
    captionParts.push(person.phone)
  }
  if (firstDate !== null) {
    captionParts.push(t('since', { date: formatDate(firstDate) }))
  }

  const changeStatus = async () => {
    const toastId = toast.loading(tCommon('saving'))
    try {
      await statusMutation.mutateAsync(!isActive)
      toast.success(isActive ? t('inactivated') : t('activated'), { id: toastId })
    } catch (error) {
      toast.error(apiErrorMessage(error), { id: toastId })
    }
  }

  return (
    <div className="flex flex-col gap-4">
      <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
        <div className="flex flex-wrap items-center gap-3">
          <Button asChild variant="ghost" size="icon" className="-ml-2">
            <Link href="/people" aria-label={t('back')}>
              <ArrowLeft aria-hidden="true" />
            </Link>
          </Button>
          <PersonAvatar fullName={person.fullName} isGenericClient={person.isGenericClient} size="lg" />
          <div className="min-w-0">
            <h1 className="text-h1">{person.isGenericClient ? t('genericClient') : person.fullName}</h1>
            <span className="text-muted-foreground">
              {person.isGenericClient ? t('genericClientCaption') : captionParts.join(' · ')}
            </span>
          </div>
          <div className="ml-auto flex items-center gap-2">
            <span
              className={cn(
                'rounded-full px-2.5 py-0.5 text-caption font-semibold',
                isActive ? 'bg-success-soft text-success-text' : 'bg-muted text-muted-foreground',
              )}
            >
              {t(`statuses.${person.status}`)}
            </span>
            {!person.isGenericClient && (
              <DropdownMenu>
                <DropdownMenuTrigger asChild>
                  <Button variant="ghost" size="icon" aria-label={t('menu.label')}>
                    <MoreHorizontal aria-hidden="true" />
                  </Button>
                </DropdownMenuTrigger>
                <DropdownMenuContent align="end" className="min-w-56">
                  <DropdownMenuItem
                    onSelect={() => {
                      setIsFormOpen(true)
                    }}
                  >
                    <Pencil aria-hidden="true" />
                    {t('menu.edit')}
                  </DropdownMenuItem>
                  <DropdownMenuItem
                    onSelect={() => {
                      setUploadType('IdentityCard')
                    }}
                  >
                    <Upload aria-hidden="true" />
                    {t('menu.upload')}
                  </DropdownMenuItem>
                  <DropdownMenuSeparator />
                  <DropdownMenuItem
                    variant={isActive ? 'destructive' : 'default'}
                    disabled={statusMutation.isPending}
                    onSelect={() => {
                      void changeStatus()
                    }}
                  >
                    {isActive ? <UserX aria-hidden="true" /> : <UserCheck aria-hidden="true" />}
                    {isActive ? t('menu.inactivate') : t('menu.activate')}
                  </DropdownMenuItem>
                </DropdownMenuContent>
              </DropdownMenu>
            )}
          </div>
        </div>
        {!isActive && <p className="mt-3 text-caption text-muted-foreground">{t('inactiveNote')}</p>}
      </section>
      {hasQuotas && <PersonMetrics summary={summary} />}
      <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex min-w-0 flex-col gap-4">
          {hasQuotas && <PersonQuotaSection summary={summary} firstName={person.fullName.split(' ')[0]} />}
          {person.isGenericClient && (
            <EmptyState icon={UserRound} title={t('genericClient')} description={t('genericClientHelp')} />
          )}
          {!person.isGenericClient && <PersonDocumentCards person={person} onUpload={setUploadType} />}
        </div>
        <aside className="flex flex-col gap-4 lg:sticky lg:top-4">
          <PersonVehiclesCard assignments={person.assignments} />
        </aside>
      </div>
      {isFormOpen && (
        <PersonFormDialog
          person={person}
          onClose={() => {
            setIsFormOpen(false)
          }}
          onSaved={() => {
            setIsFormOpen(false)
          }}
        />
      )}
      {uploadType !== null && (
        <PersonDocumentDialog
          personId={person.id}
          initialType={uploadType}
          onClose={() => {
            setUploadType(null)
          }}
        />
      )}
    </div>
  )
}
