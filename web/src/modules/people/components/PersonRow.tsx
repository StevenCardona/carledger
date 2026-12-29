'use client'

import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { HelpTip } from '@/shared/components/HelpTip'
import type { PersonListItem } from '@/shared/models/personListItem'
import { formatCop } from '@/shared/utils/formatCop'
import { describePersonBadge, type PersonBadge } from '../utils/describePersonBadge'
import { PersonAvatar } from './PersonAvatar'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import { VehicleThumbnail } from '@/shared/components/VehicleThumbnail'

interface PersonRowProps {
  person: PersonListItem
  today: string
}

/** One person (wireframe 07a): avatar, name with role and status, current vehicle and the most important badge. */
export function PersonRow({ person, today }: PersonRowProps) {
  const t = useTranslations('people')
  const badge = describePersonBadge(person, today)
  const currentVehicle = person.currentVehicles[0]

  return (
    <div className="relative grid grid-cols-[48px_minmax(0,1fr)] items-center gap-x-4 gap-y-2 border-t px-4 py-4 first:border-t-0 hover:bg-background desktop:grid-cols-[48px_minmax(0,1.2fr)_minmax(0,1fr)_220px] sm:px-5">
      <PersonAvatar fullName={person.fullName} isGenericClient={person.isGenericClient} size="md" />
      <div className="min-w-0">
        <div className="flex items-center gap-1">
          <Link
            href={`/people/${person.id}`}
            className="truncate font-semibold outline-none after:absolute after:inset-0 focus-visible:underline"
          >
            {person.isGenericClient ? t('genericClient') : person.fullName}
          </Link>
          {person.isGenericClient && (
            <span className="relative z-10">
              <HelpTip text={t('genericClientHelp')} topic={t('genericClient')} />
            </span>
          )}
        </div>
        <div className="truncate text-caption text-muted-foreground">
          {person.isGenericClient ? t('genericClientCaption') : readCaption(person, t)}
        </div>
      </div>
      <div className="col-start-2 flex min-w-0 items-center gap-2 desktop:col-start-auto">
        {person.isGenericClient && <span className="text-caption text-muted-foreground">{t('anyVehicle')}</span>}
        {!person.isGenericClient && currentVehicle !== undefined && (
          <>
            <VehicleThumbnail
              vehicleId={currentVehicle.vehicleId}
              coverPhotoId={currentVehicle.coverPhotoId}
              className="h-11 w-14"
            />
            <VehiclePlate
              plate={currentVehicle.plate}
              city={currentVehicle.municipalityName}
              isPublic={currentVehicle.service === 'Public'}
            />
          </>
        )}
        {!person.isGenericClient && currentVehicle === undefined && (
          <span className="text-caption text-muted-foreground">{t('noVehicle')}</span>
        )}
        {person.currentVehicles.length > 1 && (
          <span className="text-caption text-muted-foreground">
            {t('moreVehicles', { count: person.currentVehicles.length - 1 })}
          </span>
        )}
      </div>
      <div className="col-start-2 desktop:col-start-auto desktop:justify-self-end">
        <PersonBadgeTag badge={badge} />
      </div>
    </div>
  )
}

type Translate = ReturnType<typeof useTranslations<'people'>>

/** "Conductor · Activo · cuota $90.000 diaria". */
function readCaption(person: PersonListItem, t: Translate): string {
  const parts = [t(`roles.${person.role}`), t(`statuses.${person.status}`)]
  if (person.currentQuota !== null) {
    parts.push(
      t('quota', {
        amount: formatCop(person.currentQuota.amount),
        frequency: t(`frequencies.${person.currentQuota.frequency}`),
      }),
    )
  }
  return parts.join(' · ')
}

interface PersonBadgeTagProps {
  badge: PersonBadge
}

function PersonBadgeTag({ badge }: PersonBadgeTagProps) {
  const t = useTranslations('people')

  if (badge.kind === 'none') {
    return null
  }
  const colours: Record<Exclude<PersonBadge['kind'], 'none'>, string> = {
    inactive: 'bg-muted text-muted-foreground',
    owes: 'bg-success-soft text-success-text',
    licenceExpired: 'bg-destructive-soft text-destructive-text',
    licenceSoon: 'bg-warning-soft text-warning-text',
  }
  const text = readBadgeText(badge, t)
  return (
    <span
      className={cn('rounded-full px-2.5 py-0.5 text-caption font-semibold whitespace-nowrap', colours[badge.kind])}
    >
      {text}
    </span>
  )
}

function readBadgeText(badge: Exclude<PersonBadge, { kind: 'none' }>, t: ReturnType<typeof useTranslations<'people'>>) {
  if (badge.kind === 'owes') {
    return t('badges.owes', { amount: formatCop(badge.amount) })
  }
  if (badge.kind === 'licenceSoon') {
    return t('badges.licenceSoon', { count: badge.days })
  }
  return t(`badges.${badge.kind}`)
}
