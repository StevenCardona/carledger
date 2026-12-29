import { describe, expect, it } from 'vitest'
import { cn } from '../utils'

describe('cn', () => {
  it('keeps the colour next to a size of the type scale', () => {
    expect(cn('text-primary', 'text-caption')).toBe('text-primary text-caption')
  })

  it('lets the last size and the last colour win', () => {
    expect(cn('text-body text-primary', 'text-caption text-muted-foreground')).toBe(
      'text-caption text-muted-foreground',
    )
  })
})
