import { describe, expect, it } from 'vitest'
import type { VehicleMonth } from '../models/dashboardSummary'
import { describeMonthResult } from '../utils/describeMonthResult'
import { groupMonthsByYear } from '../utils/groupMonthsByYear'
import { readMonthOptions } from '../utils/readMonthOptions'
import { scaleRankBars } from '../utils/scaleRankBars'

function buildVehicle(leftOver: number): VehicleMonth {
  return {
    vehicleId: String(leftOver),
    plate: 'ABC123',
    municipalityName: 'Cali',
    service: 'Private',
    makeName: 'Toyota',
    lineName: 'Corolla',
    coverPhotoId: null,
    use: 'Business',
    received: 0,
    spent: 0,
    leftOver,
    result: { kind: leftOver >= 0 ? 'Profit' : 'Loss', leftOver, amount: Math.abs(leftOver) },
  }
}

describe('readMonthOptions', () => {
  it('lists this month and the eleven before it, newest first, across the year', () => {
    const options = readMonthOptions('2026-02-15')

    expect(options).toHaveLength(12)
    expect(options[0]).toEqual({ value: '2026-02', year: 2026, month: 2 })
    expect(options[1].value).toBe('2026-01')
    expect(options[2].value).toBe('2025-12')
    expect(options[11].value).toBe('2025-03')
  })
})

describe('groupMonthsByYear', () => {
  it('reads like a calendar: oldest year first and its months in order', () => {
    const years = groupMonthsByYear(readMonthOptions('2026-02-15'))

    const labels = years.map((yearGroup) => {
      const months = yearGroup.months.map((option) => {
        return option.month
      })
      return { year: yearGroup.year, months }
    })
    expect(labels).toEqual([
      { year: 2025, months: [3, 4, 5, 6, 7, 8, 9, 10, 11, 12] },
      { year: 2026, months: [1, 2] },
    ])
  })
})

describe('describeMonthResult', () => {
  it('says there are no movements only when nothing came in nor went out', () => {
    expect(describeMonthResult(0, 0, 'None')).toEqual({ word: 'NoMovements', tone: 'neutral' })
    expect(describeMonthResult(0, 0, 'Profit')).toEqual({ word: 'NoMovements', tone: 'neutral' })
  })

  it('shows the spending of a personal vehicle without income in red, with its own word', () => {
    expect(describeMonthResult(0, 13000, 'None')).toEqual({ word: 'OnlySpending', tone: 'bad' })
  })

  it('keeps the word of the API and colours it by what is left', () => {
    expect(describeMonthResult(50000, 13000, 'Profit')).toEqual({ word: 'Profit', tone: 'good' })
    expect(describeMonthResult(0, 13000, 'Loss')).toEqual({ word: 'Loss', tone: 'bad' })
    expect(describeMonthResult(5000, 13000, 'NetCost')).toEqual({ word: 'NetCost', tone: 'bad' })
  })
})

describe('scaleRankBars', () => {
  it('scales every vehicle against the largest left over, losses included', () => {
    const widths = scaleRankBars([buildVehicle(1250000), buildVehicle(580000), buildVehicle(-1062750)])

    expect(widths).toEqual([100, 46, 85])
  })

  it('keeps a tiny amount visible and draws nothing when every vehicle is at zero', () => {
    expect(scaleRankBars([buildVehicle(1000000), buildVehicle(1000)])).toEqual([100, 2])
    expect(scaleRankBars([buildVehicle(0), buildVehicle(0)])).toEqual([0, 0])
  })
})
