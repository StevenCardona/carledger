import type { TrendMonth } from '@/shared/models/monthFigures'

export interface TrendBar {
  year: number
  month: number
  received: number
  spent: number
  /** Bar heights in % of the tallest bar of the chart (0 – 100). */
  receivedHeight: number
  spentHeight: number
}

/** Column chart heights: every bar relative to the largest amount, so the chart always fills its height. */
export function scaleTrendBars(trend: TrendMonth[]): TrendBar[] {
  const amounts = trend.flatMap((trendMonth) => {
    return [trendMonth.received, trendMonth.spent]
  })
  const largestAmount = Math.max(0, ...amounts)
  return trend.map((trendMonth) => {
    return {
      ...trendMonth,
      receivedHeight: toHeight(trendMonth.received, largestAmount),
      spentHeight: toHeight(trendMonth.spent, largestAmount),
    }
  })
}

function toHeight(amount: number, largestAmount: number): number {
  if (largestAmount <= 0 || amount <= 0) {
    return 0
  }
  const height = (amount / largestAmount) * 100
  return Math.round(height)
}
