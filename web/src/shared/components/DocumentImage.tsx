'use client'

import { useMemo } from 'react'
import { PhotoImage } from './PhotoImage'

interface DocumentImageProps {
  image: Blob
  alt: string
}

/** The whole picture of a document, never cropped; a PDF (cédulas often are) opens in the browser's viewer instead. */
export function DocumentImage({ image, alt }: DocumentImageProps) {
  if (image.type === 'application/pdf') {
    return <DocumentPdf pdf={image} title={alt} />
  }
  return <PhotoImage photo={image} alt={alt} fit="contain" />
}

interface DocumentPdfProps {
  pdf: Blob
  title: string
}

function DocumentPdf({ pdf, title }: DocumentPdfProps) {
  const pdfUrl = useMemo(() => {
    return URL.createObjectURL(pdf)
  }, [pdf])

  return <iframe src={pdfUrl} title={title} className="size-full" />
}
