import { describe, expect, it } from 'vitest'
import { getInitials } from '@/shared/utils/getInitials'
import { isActivePath } from '@/shared/utils/isActivePath'

describe('isActivePath', () => {
  it('marks Inicio only on the home page', () => {
    expect(isActivePath('/', '/')).toBe(true)
    expect(isActivePath('/vehicles', '/')).toBe(false)
  })

  it('marks a section on its own page and its sub-pages', () => {
    expect(isActivePath('/vehicles', '/vehicles')).toBe(true)
    expect(isActivePath('/vehicles/123', '/vehicles')).toBe(true)
  })

  it('does not mark a section whose name only starts the same', () => {
    expect(isActivePath('/vehicles-old', '/vehicles')).toBe(false)
  })
})

describe('getInitials', () => {
  it('takes the first letter of the first two words', () => {
    expect(getInitials('Steven Cardona')).toBe('SC')
    expect(getInitials('  maría   del pilar ')).toBe('MD')
    expect(getInitials('Ana')).toBe('A')
  })

  it('gives nothing for an empty name', () => {
    expect(getInitials('   ')).toBe('')
  })
})
