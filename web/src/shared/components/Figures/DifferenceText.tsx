'use client'

import { useTranslations } from 'next-intl'
import { formatCop } from '@/shared/utils/formatCop'

interface DifferenceTextProps {
  /** This month minus the previous one, in pesos. */
  difference: number
  /** For spending, less is good; for what is left over, more is good. */
  isLessBetter: boolean
  /** "… más que en mayo" when given. */
  comparedMonth?: string
}

/** "$627.250 menos" in green when it went the good way, red otherwise. */
export function DifferenceText({ difference, isLessBetter, comparedMonth }: DifferenceTextProps) {
  const t = useTranslations('vehicleDetail.month')

  if (difference === 0) {
    return <span>{t('same')}</span>
  }
  const isGood = isLessBetter ? difference < 0 : difference > 0
  const amount = formatCop(Math.abs(difference))
  const text = readText(difference, amount, comparedMonth, t)
  return <span className={isGood ? 'text-success-text' : 'text-destructive-text'}>{text}</span>
}

function readText(
  difference: number,
  amount: string,
  comparedMonth: string | undefined,
  t: ReturnType<typeof useTranslations<'vehicleDetail.month'>>,
): string {
  if (comparedMonth === undefined) {
    return difference < 0 ? t('less', { amount }) : t('more', { amount })
  }
  if (difference < 0) {
    return t('lessThan', { amount, month: comparedMonth })
  }
  return t('moreThan', { amount, month: comparedMonth })
}
