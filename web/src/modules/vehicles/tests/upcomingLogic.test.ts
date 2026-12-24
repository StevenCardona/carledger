import { describe, expect, it } from 'vitest'
import type { UpcomingKindCounts } from '@/shared/models/upcomingList'
import { countUpcomingKind, readUpcomingKinds, toggleUpcomingStatus } from '../utils/upcomingFilters'

const byKind: UpcomingKindCounts = { obligation: 2, usefulLife: 1, maintenance: 3, licence: 1, quota: 2 }

describe('readUpcomingKinds', () => {
  it('sends no kind for "Todos los tipos" and both document kinds for "Documentos"', () => {
    expect(readUpcomingKinds('all')).toEqual([])
    expect(readUpcomingKinds('documents')).toEqual(['obligation', 'usefulLife'])
    expect(readUpcomingKinds('drivers')).toEqual(['licence'])
    expect(readUpcomingKinds('money')).toEqual(['quota'])
  })
})

describe('countUpcomingKind', () => {
  it('adds the kinds of each chip', () => {
    expect(countUpcomingKind('all', byKind)).toBe(9)
    expect(countUpcomingKind('documents', byKind)).toBe(3)
    expect(countUpcomingKind('maintenance', byKind)).toBe(3)
  })
})

describe('toggleUpcomingStatus', () => {
  it('turns Al día on and off, keeping the order the API expects', () => {
    const withOk = toggleUpcomingStatus(['overdue', 'soon'], 'ok')

    expect(withOk).toEqual(['overdue', 'soon', 'ok'])
    expect(toggleUpcomingStatus(withOk, 'ok')).toEqual(['overdue', 'soon'])
    expect(toggleUpcomingStatus(['soon'], 'overdue')).toEqual(['overdue', 'soon'])
  })

  it('never leaves every status off', () => {
    expect(toggleUpcomingStatus(['soon'], 'soon')).toEqual(['soon'])
  })
})
