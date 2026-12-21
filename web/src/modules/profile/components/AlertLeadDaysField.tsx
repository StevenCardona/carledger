'use client'

import { useTranslations } from 'next-intl'
import { useId } from 'react'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { HelpTip } from '@/shared/components/HelpTip'
import { alertLeadDayOptions } from '../constants/alertLeadDayOptions'

interface AlertLeadDaysFieldProps {
  value: number
  onChange: (days: number) => void
  /** Line under the chips (onboarding: "you can change it later"). */
  hint?: string
  disabled?: boolean
}

/** "¿Con cuánto tiempo te avisamos lo que vence?" with its ⓘ and the 5 / 10 / 15 / 20 days chips (D-31). */
export function AlertLeadDaysField({ value, onChange, hint, disabled = false }: AlertLeadDaysFieldProps) {
  const t = useTranslations('alertLeadDays')
  const labelId = useId()
  const options = alertLeadDayOptions.map((days) => {
    return { value: days, label: t('option', { days }) }
  })

  return (
    <div className="flex flex-col gap-2">
      <span className="flex items-center gap-1 font-semibold">
        <span id={labelId}>{t('label')}</span>
        <HelpTip text={t('help')} topic={t('helpTopic')} />
      </span>
      <ChoiceChips labelledBy={labelId} value={value} options={options} onChange={onChange} disabled={disabled} />
      {hint !== undefined && <span className="text-caption text-muted-foreground">{hint}</span>}
    </div>
  )
}
