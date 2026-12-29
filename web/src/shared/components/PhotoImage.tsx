'use client'

import { useMemo } from 'react'

interface PhotoImageProps {
  photo: Blob
  alt: string
}

/** A picture loaded with the token; its object URL is freed once the browser has drawn it. */
export function PhotoImage({ photo, alt }: PhotoImageProps) {
  const photoUrl = useMemo(() => {
    return URL.createObjectURL(photo)
  }, [photo])

  return (
    // An object URL cannot go through next/image.
    // eslint-disable-next-line @next/next/no-img-element
    <img
      src={photoUrl}
      alt={alt}
      className="size-full object-cover"
      onLoad={() => {
        URL.revokeObjectURL(photoUrl)
      }}
    />
  )
}
