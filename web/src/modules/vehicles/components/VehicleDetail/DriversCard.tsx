'use client'

import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { Skeleton } from '@/components/ui/skeleton'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { formatDate } from '@/shared/utils/formatDate'
import { getInitials } from '@/shared/utils/getInitials'
import { shortenName } from '@/shared/utils/shortenName'
import { useChangeAssignment } from '../../hooks/vehicleDetail/useChangeAssignment'
import { useVehicleAssignments } from '../../hooks/vehicleDetail/useVehicleAssignments'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { describePastAssignments } from '../../utils/describePastAssignments'
import { AssignPersonDialog } from './AssignPersonDialog'

interface DriversCardProps {
  vehicle: VehicleDetail
}

/** "Quién lo maneja" (wireframe 06): current people with role and date, "Quitar", "+ Asignar" and who drove it before. */
export function DriversCard({ vehicle }: DriversCardProps) {
  const t = useTranslations('vehicleDetail.drivers')
  const tRole = useTranslations('assignmentRoles')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const assignmentsQuery = useVehicleAssignments(vehicle.id)
  const changeMutation = useChangeAssignment(vehicle.id)
  const [isAssignOpen, setIsAssignOpen] = useState(false)
  const [toEnd, setToEnd] = useState<{ assignmentId: string; personName: string } | null>(null)

  const end = async (assignmentId: string) => {
    try {
      await changeMutation.mutateAsync({ kind: 'end', assignmentId })
      setToEnd(null)
      toast.success(t('ended'))
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  const assignments = assignmentsQuery.data
  const pastPeriods = assignments === undefined ? [] : describePastAssignments(assignments.history)
  const pastText = pastPeriods
    .map((period) => {
      return t('period', { name: period.name, from: period.from, to: period.to })
    })
    .join('; ')

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-2 flex items-center justify-between gap-2">
        <h2 className="text-h3">{t('title')}</h2>
        <Button
          type="button"
          variant="link"
          size="sm"
          className="px-0"
          onClick={() => {
            setIsAssignOpen(true)
          }}
        >
          {t('assign')}
        </Button>
      </div>
      {assignmentsQuery.isPending && <Skeleton className="h-14" />}
      {assignments !== undefined && assignments.current.length === 0 && (
        <p className="text-caption text-muted-foreground">{t('none')}</p>
      )}
      {assignments?.current.map((assignment) => {
        return (
          <div key={assignment.id} className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0">
            <span
              aria-hidden="true"
              className="flex size-10 shrink-0 items-center justify-center rounded-full bg-primary-soft text-sm font-bold text-primary-hover"
            >
              {getInitials(assignment.personName)}
            </span>
            <div className="min-w-0 flex-1">
              <Link href={`/people/${assignment.personId}`} className="block truncate font-semibold hover:underline">
                {shortenName(assignment.personName)}
              </Link>
              <span className="block text-caption text-muted-foreground">
                {t('since', { role: tRole(assignment.role), date: formatDate(assignment.validFrom) })}
              </span>
            </div>
            <Button
              type="button"
              variant="link"
              size="sm"
              className="px-0"
              disabled={changeMutation.isPending}
              aria-label={t('endLabel', { name: assignment.personName })}
              onClick={() => {
                setToEnd({ assignmentId: assignment.id, personName: assignment.personName })
              }}
            >
              {t('end')}
            </Button>
          </div>
        )
      })}
      {pastText !== '' && (
        <p className="mt-2 text-caption text-muted-foreground">{t('before', { periods: pastText })}</p>
      )}
      {toEnd !== null && (
        <Dialog
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) {
              setToEnd(null)
            }
          }}
        >
          <DialogContent>
            <DialogHeader>
              <DialogTitle>{t('endConfirm.title', { name: toEnd.personName })}</DialogTitle>
              <DialogDescription>{t('endConfirm.description')}</DialogDescription>
            </DialogHeader>
            <DialogFooter>
              <Button
                type="button"
                variant="outline"
                onClick={() => {
                  setToEnd(null)
                }}
              >
                {t('endConfirm.cancel')}
              </Button>
              <Button
                type="button"
                variant="destructive"
                isLoading={changeMutation.isPending}
                loadingLabel={tCommon('saving')}
                onClick={() => {
                  void end(toEnd.assignmentId)
                }}
              >
                {t('endConfirm.confirm')}
              </Button>
            </DialogFooter>
          </DialogContent>
        </Dialog>
      )}
      {isAssignOpen && (
        <AssignPersonDialog
          vehicle={vehicle}
          onClose={() => {
            setIsAssignOpen(false)
          }}
        />
      )}
    </section>
  )
}
