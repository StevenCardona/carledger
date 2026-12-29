import type { MonthlyResult } from '@/shared/models/monthFigures'

export interface MonthResultDescription {
  /** `OnlySpending`: personal use without income, which has no profit or loss (KB §10). */
  word: 'Profit' | 'Loss' | 'NetCost' | 'OnlySpending' | 'NoMovements'
  tone: 'good' | 'bad' | 'neutral'
}

/** The word and colour of a month's result; money that only went out is red (D-41), a month without movements is neutral. */
export function describeMonthResult(
  received: number,
  spent: number,
  kind: MonthlyResult['kind'],
): MonthResultDescription {
  if (received === 0 && spent === 0) {
    return { word: 'NoMovements', tone: 'neutral' }
  }
  if (kind === 'None') {
    return { word: 'OnlySpending', tone: 'bad' }
  }
  const isPositive = received - spent >= 0
  return { word: kind, tone: isPositive ? 'good' : 'bad' }
}
