import { describe, expect, it } from 'vitest'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { formatKm } from '@/shared/utils/formatKm'
import { formatMonthOfDate } from '@/shared/utils/formatMonthOfDate'
import { formatMonthName } from '@/shared/utils/formatMonthName'
import { formatPreviousMonthName } from '@/shared/utils/formatPreviousMonthName'
import { shortenName } from '@/shared/utils/shortenName'

describe('formatCop', () => {
  it('groups thousands with dots and puts no space after $', () => {
    expect(formatCop(1220965)).toBe('$1.220.965')
    expect(formatCop(1000)).toBe('$1.000')
    expect(formatCop(0)).toBe('$0')
  })

  it('drops decimals', () => {
    expect(formatCop(40965.6)).toBe('$40.966')
  })

  it('shows a negative amount without the minus: the screen paints it red', () => {
    expect(formatCop(-125520)).toBe('$125.520')
  })

  it('signs only what came in for mixed lists', () => {
    expect(formatCop(28000, { signed: true })).toBe('+$28.000')
    expect(formatCop(-40965, { signed: true })).toBe('$40.965')
    expect(formatCop(0, { signed: true })).toBe('$0')
  })
})

describe('formatDate', () => {
  it('shows a business date as the wireframes do', () => {
    expect(formatDate('2026-01-10')).toBe('10 ene 2026')
    expect(formatDate('2027-03-03')).toBe('3 mar 2027')
  })

  it('never moves the day, whatever the time zone', () => {
    expect(formatDate('2026-12-31')).toBe('31 dic 2026')
  })

  it('returns anything that is not a date as is', () => {
    expect(formatDate('sin fecha')).toBe('sin fecha')
  })
})

describe('formatKm', () => {
  it('groups kilometres and adds the unit', () => {
    expect(formatKm(48320)).toBe('48.320 km')
    expect(formatKm(5)).toBe('5 km')
  })

  it('shows a dash when there is no reading', () => {
    expect(formatKm(null)).toBe('—')
    expect(formatKm(undefined)).toBe('—')
  })
})

describe('shortenName', () => {
  it('keeps the first name and the first surname', () => {
    expect(shortenName('Carlos Andrés Restrepo Mejía')).toBe('Carlos Restrepo')
    expect(shortenName('Brayan Mosquera')).toBe('Brayan Mosquera')
    expect(shortenName('')).toBe('')
  })

  it('keeps together a surname of several words', () => {
    expect(shortenName('Juan Carlos de la Cruz Pérez')).toBe('Juan de la Cruz')
    expect(shortenName('María del Pilar Gómez Ruiz')).toBe('María Gómez')
  })

  it('leaves three words whole: the second may be a name or a surname', () => {
    expect(shortenName('Luis Fernando Ospina')).toBe('Luis Fernando Ospina')
  })
})

describe('month names', () => {
  it('writes the month as it goes inside a sentence', () => {
    expect(formatMonthName(2026, 6)).toBe('junio')
    expect(formatMonthOfDate('2023-06-14')).toBe('junio 2023')
  })

  it('goes back to December from January', () => {
    expect(formatPreviousMonthName(2026, 1)).toBe('diciembre')
    expect(formatPreviousMonthName(2026, 6)).toBe('mayo')
  })
})
