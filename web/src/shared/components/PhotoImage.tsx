'use client'

import { useMemo } from 'react'
import { cn } from '@/lib/utils'

interface PhotoImageProps {
  photo: Blob
  alt: string
  /** `contain` shows all of it (documents); `cover` fills the space (vehicles). */
  fit?: 'cover' | 'contain'
}

/** A picture loaded with the token; its object URL is freed once the browser has drawn it. */
export function PhotoImage({ photo, alt, fit = 'cover' }: PhotoImageProps) {
  const photoUrl = useMemo(() => {
    return URL.createObjectURL(photo)
  }, [photo])

  return (
    // An object URL cannot go through next/image.
    // eslint-disable-next-line @next/next/no-img-element
    <img
      src={photoUrl}
      alt={alt}
      className={cn('size-full', fit === 'cover' ? 'object-cover' : 'object-contain')}
      onLoad={() => {
        URL.revokeObjectURL(photoUrl)
      }}
    />
  )
}
