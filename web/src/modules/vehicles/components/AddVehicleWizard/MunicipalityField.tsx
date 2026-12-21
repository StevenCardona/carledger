'use client'

import { LoaderCircle, MapPin } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { FieldError } from '@/shared/components/FieldError'
import { useMunicipalitySearch } from '../../hooks/useMunicipalitySearch'

interface MunicipalityFieldProps {
  labelId: string
  municipalityId: string | null
  municipalityName: string
  onChange: (municipalityId: string | null, municipalityName: string) => void
  errorMessage: string | undefined
}

/** Ciudad de matrícula: the suggestion from the card, or a search by name (any of Colombia's municipalities). */
export function MunicipalityField({
  labelId,
  municipalityId,
  municipalityName,
  onChange,
  errorMessage,
}: MunicipalityFieldProps) {
  const t = useTranslations('addVehicle.form')
  const [query, setQuery] = useState('')
  const searchQuery = useMunicipalitySearch(query)
  const municipalities = searchQuery.data ?? []
  const hasSearched = searchQuery.isSuccess

  if (municipalityId !== null) {
    return (
      <div className="flex min-h-11 items-center justify-between gap-2 rounded-lg border bg-card px-3">
        <span className="flex items-center gap-2 font-semibold" aria-labelledby={labelId}>
          <MapPin className="size-4 text-primary" aria-hidden="true" />
          {municipalityName}
        </span>
        <Button
          type="button"
          variant="link"
          size="sm"
          onClick={() => {
            setQuery('')
            onChange(null, '')
          }}
        >
          {t('municipalityChange')}
        </Button>
      </div>
    )
  }

  return (
    <div className="flex flex-col gap-2">
      <div className="relative">
        <MapPin
          className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-muted-foreground"
          aria-hidden="true"
        />
        <Input
          className="pl-9"
          aria-labelledby={labelId}
          placeholder={t('municipalitySearch')}
          value={query}
          autoComplete="off"
          aria-invalid={errorMessage !== undefined}
          aria-describedby="vehicle-municipality-error"
          onChange={(event) => {
            setQuery(event.target.value)
          }}
        />
        {searchQuery.isFetching && (
          <LoaderCircle
            className="absolute top-1/2 right-3 size-4 -translate-y-1/2 animate-spin text-muted-foreground"
            aria-hidden="true"
          />
        )}
      </div>
      {municipalities.length > 0 && (
        <ul aria-labelledby={labelId} className="max-h-60 overflow-y-auto rounded-lg border bg-card">
          {municipalities.map((municipality) => {
            return (
              <li key={municipality.id}>
                <button
                  type="button"
                  className="flex min-h-11 w-full flex-col items-start justify-center px-3 py-1 text-left outline-none hover:bg-muted focus-visible:bg-muted"
                  onClick={() => {
                    onChange(municipality.id, municipality.name)
                  }}
                >
                  <span className="font-semibold">{municipality.name}</span>
                  <span className="text-caption text-muted-foreground">{municipality.departmentName}</span>
                </button>
              </li>
            )
          })}
        </ul>
      )}
      {hasSearched && municipalities.length === 0 && (
        <p className="text-caption text-muted-foreground">{t('municipalityNoResults')}</p>
      )}
      <FieldError id="vehicle-municipality-error" message={errorMessage} />
    </div>
  )
}
