'use client'

import { ImagePlus, Star, X } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useEffect, useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { cn } from '@/lib/utils'
import { limits } from '@/shared/constants/limits'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useSaveVehiclePhotos } from '../../hooks/vehicleDetail/useSaveVehiclePhotos'
import { useVehiclePhoto } from '../../hooks/useVehiclePhoto'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { planPhotoChanges, type PhotoDraft } from '../../utils/planPhotoChanges'
import { PhotoImage } from '../PhotoImage'

interface PhotosDialogProps {
  vehicle: VehicleDetail
  onClose: () => void
}

const photoFileTypes = ['image/jpeg', 'image/png', 'image/webp']

/** "Fotos del vehículo": add, remove and choose the cover, then one "Guardar fotos" (up to 5, all optional). */
export function PhotosDialog({ vehicle, onClose }: PhotosDialogProps) {
  const t = useTranslations('vehicleDetail.photos')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const saveMutation = useSaveVehiclePhotos(vehicle.id)
  const [drafts, setDrafts] = useState<PhotoDraft[]>(() => {
    return toSavedDrafts(vehicle.photoIds, vehicle.coverPhotoId)
  })
  const [coverIndex, setCoverIndex] = useState<number | null>(drafts.length > 0 ? 0 : null)
  const [isDragging, setIsDragging] = useState(false)

  useEffect(() => {
    return () => {
      for (const draft of drafts) {
        if (draft.kind === 'new') {
          URL.revokeObjectURL(draft.previewUrl)
        }
      }
    }
    // The previews are freed only when the dialog closes.
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  const addFiles = (files: FileList | null) => {
    if (files === null) {
      return
    }
    const newDrafts: PhotoDraft[] = []
    for (const file of Array.from(files)) {
      if (!photoFileTypes.includes(file.type)) {
        toast.error(t('wrongType'))
        continue
      }
      if (file.size > limits.vehiclePhotoMaxBytes) {
        toast.error(t('tooBig'))
        continue
      }
      newDrafts.push({ kind: 'new', file, previewUrl: URL.createObjectURL(file) })
    }
    const room = limits.vehiclePhotosMax - drafts.length
    if (newDrafts.length > room) {
      toast.error(t('tooMany', { max: limits.vehiclePhotosMax }))
    }
    const acceptedDrafts = newDrafts.slice(0, Math.max(0, room))
    setDrafts([...drafts, ...acceptedDrafts])
    if (coverIndex === null && acceptedDrafts.length > 0) {
      setCoverIndex(0)
    }
  }

  const removeDraft = (draftIndex: number) => {
    const remainingDrafts = drafts.filter((_draft, index) => {
      return index !== draftIndex
    })
    setDrafts(remainingDrafts)
    setCoverIndex(readCoverAfterRemoval(coverIndex, draftIndex, remainingDrafts.length))
  }

  const save = async () => {
    const photoChanges = planPhotoChanges(vehicle.photoIds, vehicle.coverPhotoId, drafts, coverIndex)
    try {
      await saveMutation.mutateAsync(photoChanges)
      toast.success(t('saved'))
      onClose()
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="max-h-[90dvh] overflow-y-auto sm:max-w-2xl">
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
          <DialogDescription>{t('description', { max: limits.vehiclePhotosMax })}</DialogDescription>
        </DialogHeader>
        {drafts.length < limits.vehiclePhotosMax && (
          <label
            onDragOver={(event) => {
              event.preventDefault()
              setIsDragging(true)
            }}
            onDragLeave={() => {
              setIsDragging(false)
            }}
            onDrop={(event) => {
              event.preventDefault()
              setIsDragging(false)
              addFiles(event.dataTransfer.files)
            }}
            className={cn(
              'flex cursor-pointer flex-col items-center gap-2 rounded-xl border-2 border-dashed p-6 text-center transition-colors focus-within:ring-3 focus-within:ring-ring/50',
              isDragging ? 'border-primary bg-primary-soft' : 'hover:border-primary',
            )}
          >
            <ImagePlus className="size-8 text-primary" aria-hidden="true" />
            <strong>{t('drop')}</strong>
            <span className="text-caption text-muted-foreground">{t('or')}</span>
            <span className="inline-flex min-h-9 items-center rounded-lg bg-secondary px-3 text-caption font-semibold">
              {t('choose')}
            </span>
            <input
              type="file"
              accept={photoFileTypes.join(',')}
              multiple
              className="sr-only"
              onChange={(event) => {
                addFiles(event.target.files)
                event.target.value = ''
              }}
            />
          </label>
        )}
        {drafts.length > 0 && (
          <div className="grid grid-cols-2 gap-3 sm:grid-cols-3">
            {drafts.map((draft, draftIndex) => {
              const key = draft.kind === 'saved' ? draft.photoId : draft.previewUrl
              return (
                <PhotoDraftTile
                  key={key}
                  vehicleId={vehicle.id}
                  draft={draft}
                  number={draftIndex + 1}
                  isCover={draftIndex === coverIndex}
                  onRemove={() => {
                    removeDraft(draftIndex)
                  }}
                  onMakeCover={() => {
                    setCoverIndex(draftIndex)
                  }}
                />
              )
            })}
          </div>
        )}
        <p className="text-caption text-muted-foreground">{t('optional')}</p>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button type="button" isLoading={saveMutation.isPending} loadingLabel={tCommon('uploading')} onClick={save}>
            {t('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}

interface PhotoDraftTileProps {
  vehicleId: string
  draft: PhotoDraft
  number: number
  isCover: boolean
  onRemove: () => void
  onMakeCover: () => void
}

function PhotoDraftTile({ vehicleId, draft, number, isCover, onRemove, onMakeCover }: PhotoDraftTileProps) {
  const t = useTranslations('vehicleDetail.photos')
  const savedPhotoQuery = useVehiclePhoto(vehicleId, draft.kind === 'saved' ? draft.photoId : null)

  return (
    <div
      className={cn(
        'relative aspect-[4/3] overflow-hidden rounded-[10px] bg-gradient-to-br from-border to-background',
        isCover && 'ring-2 ring-primary',
      )}
    >
      {draft.kind === 'new' && (
        // A local preview (object URL) cannot go through next/image.
        // eslint-disable-next-line @next/next/no-img-element
        <img src={draft.previewUrl} alt="" className="size-full object-cover" />
      )}
      {draft.kind === 'saved' && savedPhotoQuery.data !== undefined && (
        <PhotoImage photo={savedPhotoQuery.data} alt="" />
      )}
      <button
        type="button"
        aria-label={t('remove', { number })}
        onClick={onRemove}
        className="absolute top-1.5 right-1.5 flex size-8 items-center justify-center rounded-full bg-card/95 shadow-card outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
      >
        <X className="size-4" aria-hidden="true" />
      </button>
      <button
        type="button"
        aria-label={t('makeCover', { number })}
        aria-pressed={isCover}
        onClick={onMakeCover}
        className={cn(
          'absolute bottom-1.5 left-1.5 inline-flex min-h-8 items-center gap-1 rounded-full px-2.5 text-caption font-semibold shadow-card outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
          isCover ? 'bg-primary text-primary-foreground' : 'bg-card/95 text-muted-foreground',
        )}
      >
        <Star className={cn('size-3.5', isCover && 'fill-current')} aria-hidden="true" />
        {t('cover')}
      </button>
    </div>
  )
}

/** Saved photos with the cover first, as the gallery shows them. */
function toSavedDrafts(photoIds: string[], coverPhotoId: string | null): PhotoDraft[] {
  const orderedPhotoIds =
    coverPhotoId === null
      ? photoIds
      : [
          coverPhotoId,
          ...photoIds.filter((photoId) => {
            return photoId !== coverPhotoId
          }),
        ]
  return orderedPhotoIds.map((photoId) => {
    return { kind: 'saved', photoId }
  })
}

function readCoverAfterRemoval(coverIndex: number | null, removedIndex: number, remainingCount: number): number | null {
  if (remainingCount === 0 || coverIndex === null) {
    return remainingCount === 0 ? null : 0
  }
  if (coverIndex === removedIndex) {
    return 0
  }
  if (coverIndex > removedIndex) {
    return coverIndex - 1
  }
  return coverIndex
}
