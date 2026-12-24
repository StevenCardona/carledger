import { describe, expect, it } from 'vitest'
import type { VehicleMonth } from '../models/dashboardSummary'
import { readMonthOptions } from '../utils/readMonthOptions'
import { scaleRankBars } from '../utils/scaleRankBars'

function buildVehicle(leftOver: number): VehicleMonth {
  return {
    vehicleId: String(leftOver),
    plate: 'ABC123',
    makeName: 'Toyota',
    lineName: 'Corolla',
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
