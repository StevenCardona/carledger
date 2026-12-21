import { describe, expect, it } from 'vitest'
import { maskDocumentNumber } from '../utils/maskDocumentNumber'

describe('maskDocumentNumber', () => {
  it('shows only the last four digits', () => {
    expect(maskDocumentNumber('1020457788')).toBe('···· 7788')
  })

  it('ignores dots and spaces as printed on the cédula', () => {
    expect(maskDocumentNumber('1.020.457.788')).toBe('···· 7788')
  })
})
