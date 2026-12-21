'use client'

import { Camera, CircleCheck } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useId, useState, type ChangeEvent, type DragEvent } from 'react'
import { cn } from '@/lib/utils'
import { documentFileTypes } from '@/shared/constants/documentFileTypes'
import { limits } from '@/shared/constants/limits'
import { checkDocumentFile, type DocumentFileProblem } from '@/shared/utils/checkDocumentFile'

interface CaptureTileProps {
  label: string
  isOptional: boolean
  file: File | null
  onFileChange: (file: File) => void
  disabled?: boolean
}

const bytesPerMegabyte = 1024 * 1024

/** One side of a document: tap to take or pick a photo (camera on a phone), or drop it on a computer. */
export function CaptureTile({ label, isOptional, file, onFileChange, disabled = false }: CaptureTileProps) {
  const t = useTranslations('documentCapture')
  const inputId = useId()
  const [problem, setProblem] = useState<DocumentFileProblem | null>(null)
  const [isDragOver, setIsDragOver] = useState(false)

  const acceptFile = (candidateFile: File | undefined) => {
    if (candidateFile === undefined) {
      return
    }
    const fileProblem = checkDocumentFile(candidateFile)
    setProblem(fileProblem)
    if (fileProblem === null) {
      onFileChange(candidateFile)
    }
  }

  const handleInputChange = (event: ChangeEvent<HTMLInputElement>) => {
    const pickedFile = event.target.files?.[0]
    acceptFile(pickedFile)
    // Lets the same file be picked again after fixing a problem.
    event.target.value = ''
  }

  const handleDrop = (event: DragEvent<HTMLLabelElement>) => {
    event.preventDefault()
    setIsDragOver(false)
    if (disabled) {
      return
    }
    const droppedFile = event.dataTransfer.files[0]
    acceptFile(droppedFile)
  }

  const maxMegabytes = limits.documentFileMaxBytes / bytesPerMegabyte
  const hasFile = file !== null

  return (
    <div className="flex flex-1 flex-col gap-2">
      <label
        htmlFor={inputId}
        onDragOver={(event) => {
          event.preventDefault()
          setIsDragOver(true)
        }}
        onDragLeave={() => {
          setIsDragOver(false)
        }}
        onDrop={handleDrop}
        className={cn(
          'flex min-h-48 flex-1 cursor-pointer flex-col items-center justify-center gap-2 rounded-xl border-2 border-dashed p-4 text-center transition-colors',
          'focus-within:ring-3 focus-within:ring-ring/50',
          hasFile && 'border-success bg-success-soft',
          !hasFile && 'bg-card hover:border-primary hover:bg-primary-soft',
          isDragOver && 'border-primary bg-primary-soft',
          disabled && 'pointer-events-none opacity-60',
        )}
      >
        {hasFile && <CircleCheck className="size-7 text-success-text" aria-hidden="true" />}
        {!hasFile && <Camera className="size-7 text-primary" aria-hidden="true" />}
        <span className="font-semibold">
          {label}
          {isOptional && <span className="font-normal text-muted-foreground"> ({t('optional')})</span>}
        </span>
        {hasFile && (
          <span className="max-w-full truncate text-caption text-success-text">
            {t('ready')} · {file.name}
          </span>
        )}
        <span className="mt-1 rounded-lg border border-primary bg-card px-3 py-1.5 text-caption font-semibold text-primary">
          {hasFile ? t('change') : t('pick')}
        </span>
        {!hasFile && <span className="hidden text-caption text-muted-foreground desktop:block">{t('dropHint')}</span>}
        <input
          id={inputId}
          type="file"
          accept={documentFileTypes.join(',')}
          capture="environment"
          className="sr-only"
          disabled={disabled}
          onChange={handleInputChange}
        />
      </label>
      {problem !== null && (
        <p role="alert" className="text-caption text-destructive-text">
          {t(problem, { max: maxMegabytes })}
        </p>
      )}
    </div>
  )
}
