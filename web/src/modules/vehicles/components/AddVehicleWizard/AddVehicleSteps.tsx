import { Check } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'

const stepKeys = ['capture', 'form', 'confirm'] as const

interface AddVehicleStepsProps {
  /** 0: card photo, 1: vehicle data, 2: confirm. */
  currentStepIndex: number
}

/** The three steps of Agregar vehículo (wireframes 05a–05d); done steps show a check. */
export function AddVehicleSteps({ currentStepIndex }: AddVehicleStepsProps) {
  const t = useTranslations('addVehicle.steps')

  return (
    <ol aria-label={t('label')} className="flex flex-wrap items-center gap-x-4 gap-y-2">
      {stepKeys.map((stepKey, stepIndex) => {
        const isDone = stepIndex < currentStepIndex
        const isCurrent = stepIndex === currentStepIndex
        return (
          <li
            key={stepKey}
            aria-current={isCurrent ? 'step' : undefined}
            className={cn(
              'flex items-center gap-2 text-caption',
              isCurrent ? 'font-semibold' : 'text-muted-foreground',
            )}
          >
            <span
              className={cn(
                'flex size-7 items-center justify-center rounded-full border text-caption font-semibold',
                isCurrent && 'border-primary bg-primary text-primary-foreground',
                isDone && 'border-success bg-success-soft text-success-text',
                !isCurrent && !isDone && 'bg-card',
              )}
            >
              {isDone ? <Check className="size-4" aria-hidden="true" /> : stepIndex + 1}
            </span>
            {t(stepKey)}
          </li>
        )
      })}
    </ol>
  )
}
