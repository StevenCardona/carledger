'use client'

import { useMemo } from 'react'

interface DocumentImageProps {
  image: Blob
  alt: string
}

/** A picture loaded with the token; a PDF (cédulas often are) opens in the browser's viewer instead. */
export function DocumentImage({ image, alt }: DocumentImageProps) {
  const imageUrl = useMemo(() => {
    return URL.createObjectURL(image)
  }, [image])

  if (image.type === 'application/pdf') {
    return <iframe src={imageUrl} title={alt} className="size-full" />
  }

  return (
    // An object URL cannot go through next/image.
    // eslint-disable-next-line @next/next/no-img-element
    <img
      src={imageUrl}
      alt={alt}
      className="size-full object-contain"
      onLoad={() => {
        URL.revokeObjectURL(imageUrl)
      }}
    />
  )
}
