'use client'

import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { formatDate } from '@/shared/utils/formatDate'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import { VehicleThumbnail } from '@/shared/components/VehicleThumbnail'
import type { PersonAssignment } from '../models/personDetail'
import { splitAssignments } from '../utils/splitAssignments'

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
            role={tRole(assignment.role)}
            dates={t('since', { date: formatDate(assignment.validFrom) })}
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
                role={tRole(assignment.role)}
                dates={t('between', {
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
  role: string
  dates: string
}

/** The photo, the vehicle's name and, under it, the role and the dates with the plate beside them. */
function VehicleRow({ assignment, role, dates }: VehicleRowProps) {
  return (
    <Link
      href={`/vehicles/${assignment.vehicleId}`}
      className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0 hover:bg-background"
    >
      <VehicleThumbnail vehicleId={assignment.vehicleId} coverPhotoId={assignment.coverPhotoId} className="size-16" />
      <div className="min-w-0 flex-1">
        <strong className="block truncate">
          {assignment.makeName} {assignment.lineName}
        </strong>
        <div className="flex items-center justify-between gap-2">
          <span className="min-w-0 text-caption text-muted-foreground">
            <span className="block">{role}</span>
            <span className="block">{dates}</span>
          </span>
          <VehiclePlate
            plate={assignment.plate}
            city={assignment.municipalityName}
            isPublic={assignment.service === 'Public'}
          />
        </div>
      </div>
    </Link>
  )
}

function readMonth(date: string): string {
  const [year, month] = date.split('-').map(Number)
  return formatMonthYear(year, month).toLowerCase()
}
