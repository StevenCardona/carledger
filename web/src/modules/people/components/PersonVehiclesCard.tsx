'use client'

import { CarFront } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { formatDate } from '@/shared/utils/formatDate'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { PersonAssignment } from '../models/personDetail'
import { splitAssignments } from '../utils/splitAssignments'
import { VehiclePlate } from '@/shared/components/VehiclePlate'

interface PersonVehiclesCardProps {
  assignments: PersonAssignment[]
}

/** "Vehículos": what the person drives now and what they drove before, with role and dates. */
export function PersonVehiclesCard({ assignments }: PersonVehiclesCardProps) {
  const t = useTranslations('people.vehicles')
  const tRole = useTranslations('assignmentRoles')
  const { current, past } = splitAssignments(assignments)

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <h2 className="mb-3 text-h3">{t('title')}</h2>
      {current.length === 0 && <p className="text-caption text-muted-foreground">{t('none')}</p>}
      {current.map((assignment) => {
        return (
          <VehicleRow
            key={assignment.assignmentId}
            assignment={assignment}
            caption={t('since', { role: tRole(assignment.role), date: formatDate(assignment.validFrom) })}
          />
        )
      })}
      {past.length > 0 && (
        <>
          <div className="mt-3 border-b pb-1 text-caption font-semibold text-muted-foreground">{t('before')}</div>
          {past.map((assignment) => {
            return (
              <VehicleRow
                key={assignment.assignmentId}
                assignment={assignment}
                caption={t('between', {
                  role: tRole(assignment.role),
                  from: readMonth(assignment.validFrom),
                  to: readMonth(assignment.validTo ?? assignment.validFrom),
                })}
              />
            )
          })}
        </>
      )}
    </section>
  )
}

interface VehicleRowProps {
  assignment: PersonAssignment
  caption: string
}

function VehicleRow({ assignment, caption }: VehicleRowProps) {
  return (
    <Link
      href={`/vehicles/${assignment.vehicleId}`}
      className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0 hover:bg-background"
    >
      <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-muted text-muted-foreground">
        <CarFront className="size-5" aria-hidden="true" />
      </span>
      <div className="min-w-0 flex-1">
        <div className="flex flex-wrap items-center gap-2">
          <strong className="truncate">
            {assignment.makeName} {assignment.lineName}
          </strong>
          <VehiclePlate
            plate={assignment.plate}
            city={assignment.municipalityName}
            isPublic={assignment.service === 'Public'}
          />
        </div>
        <span className="block text-caption text-muted-foreground">{caption}</span>
      </div>
    </Link>
  )
}

function readMonth(date: string): string {
  const [year, month] = date.split('-').map(Number)
  return formatMonthYear(year, month).toLowerCase()
}
