import { describe, expect, it } from 'vitest'
import { checkDocumentFile } from '@/shared/utils/checkDocumentFile'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'

function fakeFile(type: string, sizeInBytes: number): File {
  return new File([new Uint8Array(sizeInBytes)], 'document', { type })
}

describe('checkDocumentFile', () => {
  it('accepts photos and PDFs up to 5 MB', () => {
    expect(checkDocumentFile(fakeFile('image/jpeg', 1000))).toBeNull()
    expect(checkDocumentFile(fakeFile('image/png', 1000))).toBeNull()
    expect(checkDocumentFile(fakeFile('image/webp', 1000))).toBeNull()
    expect(checkDocumentFile(fakeFile('application/pdf', 5 * 1024 * 1024))).toBeNull()
  })

  it('refuses other types and bigger files', () => {
    expect(checkDocumentFile(fakeFile('image/heic', 1000))).toBe('invalidType')
    expect(checkDocumentFile(fakeFile('image/jpeg', 5 * 1024 * 1024 + 1))).toBe('tooLarge')
  })
})

describe('toBusinessDate', () => {
  it('gives the Colombian day of a UTC timestamp', () => {
    expect(toBusinessDate('2026-01-10T15:00:00Z')).toBe('2026-01-10')
  })

  it('keeps the previous day late at night in Bogotá (UTC−5)', () => {
    expect(toBusinessDate('2026-01-11T03:30:00Z')).toBe('2026-01-10')
  })
})
