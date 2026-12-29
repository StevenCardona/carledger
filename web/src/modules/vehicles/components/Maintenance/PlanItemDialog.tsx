'use client'

import { CalendarDays, CalendarRange, Gauge } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { FieldError } from '@/shared/components/FieldError'
import { HelpTip } from '@/shared/components/HelpTip'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { readToday } from '@/shared/utils/readToday'
import { useUpdatePlanItem } from '../../hooks/maintenance/useUpdatePlanItem'
import type { MaintenancePlanItem } from '../../models/maintenance'
import { checkPlanItemChange } from '../../utils/checkPlanItemChange'

interface PlanItemDialogProps {
  vehicleId: string
  item: MaintenancePlanItem
  onClose: () => void
}

/** "¿Cuándo fue el último?" and "Ajustar": last date and km, interval, or take it out of the plan. */
export function PlanItemDialog({ vehicleId, item, onClose }: PlanItemDialogProps) {
  const t = useTranslations('maintenance.planItem')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const updateMutation = useUpdatePlanItem(vehicleId)
  const [today] = useState(readToday)
  const isEntered = item.lastSource !== 'Record'
  const [lastDoneDate, setLastDoneDate] = useState(item.lastSource === 'Entered' ? (item.lastDate ?? '') : '')
  const [lastDoneKm, setLastDoneKm] = useState(
    item.lastSource === 'Entered' && item.lastKm !== null ? String(item.lastKm) : '',
  )
  const [intervalKm, setIntervalKm] = useState(item.intervalKm === null ? '' : String(item.intervalKm))
  const [intervalMonths, setIntervalMonths] = useState(item.intervalMonths === null ? '' : String(item.intervalMonths))
  const [errorKey, setErrorKey] = useState<'numbersOnly' | 'intervalRequired' | 'futureDate' | null>(null)

  const save = async (isActive: boolean) => {
    const values = { lastDoneDate, lastDoneKm, intervalKm, intervalMonths, isActive }
    const problem = checkPlanItemChange(values, today)
    setErrorKey(problem)
    if (problem !== null) {
      return
    }
    const change = {
      intervalKm: intervalKm === '' ? null : Number(intervalKm),
      intervalMonths: intervalMonths === '' ? null : Number(intervalMonths),
      isActive,
      lastDoneDate: isEntered && lastDoneDate !== '' ? lastDoneDate : null,
      lastDoneKm: isEntered && lastDoneKm !== '' ? Number(lastDoneKm) : null,
    }
    try {
      await updateMutation.mutateAsync({ maintenanceTypeId: item.maintenanceTypeId, change })
      toast.success(isActive ? t('saved') : t('removed'))
      onClose()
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
      <DialogContent aria-describedby={undefined} className="sm:max-w-xl">
        <DialogHeader className="flex-row items-center gap-1">
          <DialogTitle>{item.name}</DialogTitle>
          <HelpTip text={isEntered ? t('help') : t('helpFromRecord')} topic={item.name} />
        </DialogHeader>
        <div className="flex flex-col gap-6">
          {isEntered && (
            <fieldset className="flex flex-col gap-4">
              <legend className="mb-4 font-semibold">{t('lastTitle')}</legend>
              <div className="grid gap-6 sm:grid-cols-2">
                <TextField
                  id="plan-last-date"
                  label={t('lastDate')}
                  requirement="optional"
                  icon={CalendarDays}
                  type="date"
                  max={today}
                  autoFocus
                  value={lastDoneDate}
                  onChange={(event) => {
                    setLastDoneDate(event.target.value)
                  }}
                />
                <TextField
                  id="plan-last-km"
                  label={t('lastKm')}
                  requirement="optional"
                  icon={Gauge}
                  inputMode="numeric"
                  value={lastDoneKm}
                  onChange={(event) => {
                    setLastDoneKm(event.target.value)
                  }}
                />
              </div>
            </fieldset>
          )}
          <fieldset className="flex flex-col gap-4">
            <legend className="mb-4 font-semibold">{t('intervalTitle')}</legend>
            <div className="grid gap-6 sm:grid-cols-2">
              <TextField
                id="plan-interval-km"
                label={t('intervalKm')}
                requirement="optional"
                icon={Gauge}
                inputMode="numeric"
                autoFocus={!isEntered}
                value={intervalKm}
                onChange={(event) => {
                  setIntervalKm(event.target.value)
                }}
              />
              <TextField
                id="plan-interval-months"
                label={t('intervalMonths')}
                requirement="optional"
                icon={CalendarRange}
                inputMode="numeric"
                value={intervalMonths}
                onChange={(event) => {
                  setIntervalMonths(event.target.value)
                }}
              />
            </div>
          </fieldset>
          <FieldError id="plan-item-error" message={errorKey === null ? undefined : t(`errors.${errorKey}`)} />
        </div>
        <DialogFooter className="sm:justify-between">
          {item.isActive && (
            <Button
              type="button"
              variant="ghost"
              disabled={updateMutation.isPending}
              onClick={() => {
                void save(false)
              }}
            >
              {t('remove')}
            </Button>
          )}
          <div className="flex flex-col-reverse gap-2 sm:flex-row">
            <Button type="button" variant="outline" onClick={onClose}>
              {tCommon('cancel')}
            </Button>
            <Button
              type="button"
              isLoading={updateMutation.isPending}
              loadingLabel={tCommon('saving')}
              onClick={() => {
                void save(true)
              }}
            >
              {tCommon('save')}
            </Button>
          </div>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
