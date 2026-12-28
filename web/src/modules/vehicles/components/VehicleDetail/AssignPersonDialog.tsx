'use client'

import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { usePeople } from '@/shared/hooks/usePeople'
import { readToday } from '@/shared/utils/readToday'
import { useChangeAssignment } from '../../hooks/vehicleDetail/useChangeAssignment'
import type { Assignment } from '../../models/assignment'
import type { AssignmentRole, VehicleDetail } from '../../models/vehicleDetail'

interface AssignPersonDialogProps {
  vehicle: VehicleDetail
  onClose: () => void
}

const assignmentRoles: AssignmentRole[] = ['MainDriver', 'RelayDriver', 'Helper']

/** "¿Quién maneja el Corolla?" (wireframe 11): person, role and start date; warnings show after saving and never block. */
export function AssignPersonDialog({ vehicle, onClose }: AssignPersonDialogProps) {
  const t = useTranslations('vehicleDetail.assign')
  const tRole = useTranslations('assignmentRoles')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const peopleQuery = usePeople('Active')
  const changeMutation = useChangeAssignment(vehicle.id)
  const [today] = useState(readToday)
  const [personId, setPersonId] = useState('')
  const [role, setRole] = useState<AssignmentRole>('MainDriver')
  const [validFrom, setValidFrom] = useState(today)
  const [saved, setSaved] = useState<Assignment | null>(null)

  const people = (peopleQuery.data?.pages ?? [])
    .flatMap((page) => {
      return page.items
    })
    .filter((person) => {
      return !person.isGenericClient
    })

  const assign = async () => {
    try {
      const assignment = await changeMutation.mutateAsync({
        kind: 'assign',
        assignment: { personId, role, validFrom },
      })
      toast.success(t('saved', { name: assignment.personName }))
      if (assignment.warnings.length === 0) {
        onClose()
        return
      }
      setSaved(assignment)
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="sm:max-w-lg">
        <DialogHeader>
          <DialogTitle>{t('title', { line: vehicle.lineName })}</DialogTitle>
          {saved === null && <RequiredNote />}
        </DialogHeader>
        {saved !== null && (
          <div className="flex flex-col gap-2">
            {saved.warnings.map((warning) => {
              return (
                <p
                  key={warning.code}
                  role="status"
                  className="rounded-xl bg-warning-soft p-3 text-caption text-warning-text"
                >
                  {warning.detail}
                </p>
              )
            })}
          </div>
        )}
        {saved === null && (
          <div className="flex flex-col gap-4">
            <div className="flex flex-col gap-1.5">
              <FieldLabel htmlFor="assign-person" requirement="required">
                {t('person')}
              </FieldLabel>
              <NativeSelect
                id="assign-person"
                value={personId}
                disabled={peopleQuery.isPending}
                onChange={(event) => {
                  setPersonId(event.target.value)
                }}
              >
                <option value="">{peopleQuery.isPending ? tCommon('loading') : t('pickPerson')}</option>
                {people.map((person) => {
                  return (
                    <option key={person.id} value={person.id}>
                      {person.fullName}
                    </option>
                  )
                })}
              </NativeSelect>
              {peopleQuery.isError && <p className="text-caption text-destructive-text">{tCommon('listError')}</p>}
              {peopleQuery.isSuccess && people.length === 0 && (
                <p className="text-caption text-muted-foreground">
                  {t('noPeople')}{' '}
                  <Link href="/people" className="font-semibold text-primary hover:underline">
                    {t('addPeople')}
                  </Link>
                </p>
              )}
            </div>
            <div className="flex flex-col gap-1.5">
              <FieldLabel id="assign-role" requirement="required">
                {t('role')}
              </FieldLabel>
              <ChoiceChips
                labelledBy="assign-role"
                value={role}
                options={assignmentRoles.map((assignmentRole) => {
                  return { value: assignmentRole, label: tRole(assignmentRole) }
                })}
                onChange={setRole}
              />
            </div>
            <div className="flex flex-col gap-1.5">
              <FieldLabel htmlFor="assign-from" requirement="required">
                {t('from')}
              </FieldLabel>
              <input
                id="assign-from"
                type="date"
                max={today}
                value={validFrom}
                className="h-11 rounded-lg border border-input bg-card px-3"
                onChange={(event) => {
                  setValidFrom(event.target.value)
                }}
              />
            </div>
          </div>
        )}
        <DialogFooter>
          {saved !== null && (
            <Button type="button" onClick={onClose}>
              {tCommon('continue')}
            </Button>
          )}
          {saved === null && (
            <>
              <Button type="button" variant="outline" onClick={onClose}>
                {tCommon('cancel')}
              </Button>
              <Button
                type="button"
                disabled={personId === '' || validFrom === ''}
                isLoading={changeMutation.isPending}
                loadingLabel={tCommon('saving')}
                onClick={() => {
                  void assign()
                }}
              >
                {t('submit')}
              </Button>
            </>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
