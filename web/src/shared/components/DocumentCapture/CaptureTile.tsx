'use client'

import { CircleCheck, CloudUpload } from 'lucide-react'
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
          'flex min-h-[220px] flex-1 cursor-pointer flex-col items-center justify-center gap-2.5 rounded-2xl border-2 border-dashed p-4 text-center text-muted-foreground transition-colors',
          'focus-within:ring-3 focus-within:ring-ring/50',
          hasFile && 'border-solid border-success bg-success-soft text-foreground',
          !hasFile && 'bg-background hover:border-primary hover:bg-primary-soft',
          isDragOver && 'border-primary bg-primary-soft',
          disabled && 'pointer-events-none opacity-60',
        )}
      >
        {hasFile && <CircleCheck className="size-10 text-success" aria-hidden="true" />}
        {!hasFile && <CloudUpload className="size-10 text-primary" aria-hidden="true" />}
        <span className="font-semibold text-foreground">
          {label}
          {isOptional && <span className="font-normal text-muted-foreground"> ({t('optional')})</span>}
        </span>
        {hasFile && (
          <span className="inline-flex max-w-full items-center gap-1 rounded-full bg-card px-2 py-0.5 text-caption font-semibold text-success-text">
            <CircleCheck className="size-3.5 shrink-0" aria-hidden="true" />
            <span className="truncate">
              {t('ready')} · {file.name}
            </span>
          </span>
        )}
        {!hasFile && <span className="hidden text-caption desktop:block">{t('dropHint')}</span>}
        <span className="rounded-lg border border-primary bg-card px-3 py-1.5 text-caption font-semibold text-primary">
          {hasFile ? t('change') : t('pick')}
        </span>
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
