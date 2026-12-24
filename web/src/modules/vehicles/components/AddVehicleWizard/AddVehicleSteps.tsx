import { Check } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'

const stepKeys = ['capture', 'form', 'confirm'] as const

interface AddVehicleStepsProps {
  /** 0: card photo, 1: vehicle data, 2: confirm. */
  currentStepIndex: number
}

/** The three steps of Agregar vehículo (wireframes 05a–05d): dots joined by a line; labels hidden on a phone. */
export function AddVehicleSteps({ currentStepIndex }: AddVehicleStepsProps) {
  const t = useTranslations('addVehicle.steps')

  return (
    <ol aria-label={t('label')} className="flex items-start">
      {stepKeys.map((stepKey, stepIndex) => {
        const isDone = stepIndex < currentStepIndex
        const isCurrent = stepIndex === currentStepIndex
        return (
          <li
            key={stepKey}
            aria-current={isCurrent ? 'step' : undefined}
            className="relative flex min-w-0 flex-1 flex-col items-center gap-1.5"
          >
            {stepIndex > 0 && (
              <span
                aria-hidden="true"
                className={cn('absolute top-4 right-1/2 h-0.5 w-full', isDone ? 'bg-success' : 'bg-border')}
              />
            )}
            <span
              className={cn(
                'relative z-10 flex size-[34px] items-center justify-center rounded-full border-2 text-caption font-bold',
                isCurrent && 'border-primary bg-primary text-primary-foreground ring-4 ring-primary-soft',
                isDone && 'border-success-text bg-success-text text-primary-foreground',
                !isCurrent && !isDone && 'border-border bg-card text-muted-foreground',
              )}
            >
              {isDone ? <Check className="size-4" aria-hidden="true" /> : stepIndex + 1}
            </span>
            <span
              className={cn(
                'hidden text-center text-caption font-semibold sm:block',
                isCurrent && 'text-primary',
                isDone && 'text-foreground',
                !isCurrent && !isDone && 'text-muted-foreground',
              )}
            >
              {t(stepKey)}
            </span>
          </li>
        )
      })}
    </ol>
  )
}
