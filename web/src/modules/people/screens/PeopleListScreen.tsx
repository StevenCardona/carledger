'use client'

import { Plus, Users } from 'lucide-react'
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { EmptyState } from '@/shared/components/EmptyState'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { PageHeader } from '@/shared/components/PageHeader'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { usePeople } from '@/shared/hooks/usePeople'
import type { PersonStatus } from '@/shared/models/personListItem'
import { readToday } from '@/shared/utils/readToday'
import { PersonFormDialog } from '../components/PersonFormDialog'
import { PersonRow } from '../components/PersonRow'

/** Conductores (wireframe 07a): drivers and helpers, "Cliente ocasional" first. */
export function PeopleListScreen() {
  const t = useTranslations()
  const apiErrorMessage = useApiErrorMessage()
  const router = useRouter()
  const [status, setStatus] = useState<PersonStatus>('Active')
  const [isFormOpen, setIsFormOpen] = useState(false)
  const [today] = useState(readToday)
  const peopleQuery = usePeople(status)

  const addButton = (
    <Button
      type="button"
      onClick={() => {
        setIsFormOpen(true)
      }}
    >
      <Plus aria-hidden="true" />
      {t('people.add')}
    </Button>
  )
  const people = peopleQuery.data?.pages.flatMap((page) => {
    return page.items
  })
  const registeredCount = (people ?? []).filter((person) => {
    return !person.isGenericClient
  }).length
  const title = registeredCount > 0 ? t('people.count', { count: registeredCount }) : t('pages.people.title')

  return (
    <div className="flex flex-col gap-4">
      <PageHeader title={title} subtitle={t('pages.people.subtitle')} actions={addButton} />
      <div className="flex flex-col gap-4">
        <span id="people-status-filter" className="sr-only">
          {t('people.filterLabel')}
        </span>
        <ChoiceChips
          labelledBy="people-status-filter"
          value={status}
          options={[
            { value: 'Active', label: t('people.filters.Active') },
            { value: 'Inactive', label: t('people.filters.Inactive') },
          ]}
          onChange={setStatus}
        />
        {peopleQuery.isPending && <LoadingState cardCount={2} />}
        {peopleQuery.isError && (
          <ErrorState
            message={apiErrorMessage(peopleQuery.error)}
            onRetry={() => {
              void peopleQuery.refetch()
            }}
          />
        )}
        {people !== undefined && people.length === 0 && (
          <EmptyState icon={Users} title={t('people.emptyTitle')} description={t('people.emptyDescription')} />
        )}
        {people !== undefined && people.length > 0 && (
          <div className="overflow-hidden rounded-2xl bg-card shadow-card">
            {people.map((person) => {
              return <PersonRow key={person.id} person={person} today={today} />
            })}
          </div>
        )}
        {peopleQuery.hasNextPage && (
          <Button
            variant="outline"
            className="self-center"
            isLoading={peopleQuery.isFetchingNextPage}
            loadingLabel={t('common.loading')}
            onClick={() => {
              void peopleQuery.fetchNextPage()
            }}
          >
            {t('vehicles.loadMore')}
          </Button>
        )}
      </div>
      {isFormOpen && (
        <PersonFormDialog
          person={null}
          onClose={() => {
            setIsFormOpen(false)
          }}
          onSaved={(person) => {
            setIsFormOpen(false)
            router.push(`/people/${person.id}`)
          }}
        />
      )}
    </div>
  )
}
