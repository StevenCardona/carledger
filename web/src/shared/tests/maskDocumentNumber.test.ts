import { describe, expect, it } from 'vitest'
import { maskDocumentNumber } from '@/shared/utils/maskDocumentNumber'

describe('maskDocumentNumber', () => {
  it('shows only the last four digits', () => {
    expect(maskDocumentNumber('1020457788')).toBe('···· 7788')
  })

  it('ignores dots and spaces as printed on the cédula', () => {
    expect(maskDocumentNumber('1.020.457.788')).toBe('···· 7788')
  })

  it('keeps the letters of a foreign document', () => {
    expect(maskDocumentNumber('XA-90 12B')).toBe('···· 012B')
  })
})
