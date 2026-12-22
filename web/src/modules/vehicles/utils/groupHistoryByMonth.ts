import type { HistoryItem, HistoryMonth } from '../models/vehicleHistory'

export interface HistoryMonthGroup {
  year: number
  month: number
  /** Totals of the whole month with the same filter (from the API), not only of the loaded items. */
  spent: number
  received: number
  items: HistoryItem[]
}

/** Groups the loaded movements (newest first) under their month, with the month totals the API sends. */
export function groupHistoryByMonth(items: HistoryItem[], months: HistoryMonth[]): HistoryMonthGroup[] {
  const groups: HistoryMonthGroup[] = []
  for (const item of items) {
    const [year, month] = item.date.split('-').map(Number)
    let group = groups.find((candidateGroup) => {
      return candidateGroup.year === year && candidateGroup.month === month
    })
    if (group === undefined) {
      const totals = months.find((monthTotals) => {
        return monthTotals.year === year && monthTotals.month === month
      })
      group = { year, month, spent: totals?.spent ?? 0, received: totals?.received ?? 0, items: [] }
      groups.push(group)
    }
    group.items.push(item)
  }
  return groups
}
