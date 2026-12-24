/** A photo in the "Fotos del vehículo" dialog: already saved, or picked and not uploaded yet. */
export type PhotoDraft = { kind: 'saved'; photoId: string } | { kind: 'new'; file: File; previewUrl: string }

export type CoverChoice = { kind: 'saved'; photoId: string } | { kind: 'new'; newFileIndex: number }

export interface PhotoChanges {
  removedPhotoIds: string[]
  newFiles: File[]
  /** Null when the cover stays as it is. */
  cover: CoverChoice | null
}

/**
 * What "Guardar fotos" has to send, from the saved photos and the dialog's drafts.
 * `coverIndex` points into `drafts`; the cover is sent only when it changed.
 */
export function planPhotoChanges(
  savedPhotoIds: string[],
  savedCoverPhotoId: string | null,
  drafts: PhotoDraft[],
  coverIndex: number | null,
): PhotoChanges {
  const keptPhotoIds = drafts.flatMap((draft) => {
    return draft.kind === 'saved' ? [draft.photoId] : []
  })
  const removedPhotoIds = savedPhotoIds.filter((photoId) => {
    return !keptPhotoIds.includes(photoId)
  })
  const newDrafts = drafts.filter((draft) => {
    return draft.kind === 'new'
  })
  const newFiles = newDrafts.map((draft) => {
    return draft.file
  })
  const cover = chooseCover(drafts, newDrafts, coverIndex, savedCoverPhotoId)
  return { removedPhotoIds, newFiles, cover }
}

function chooseCover(
  drafts: PhotoDraft[],
  newDrafts: PhotoDraft[],
  coverIndex: number | null,
  savedCoverPhotoId: string | null,
): CoverChoice | null {
  if (coverIndex === null) {
    return null
  }
  const coverDraft = drafts[coverIndex]
  if (coverDraft === undefined) {
    return null
  }
  if (coverDraft.kind === 'saved') {
    if (coverDraft.photoId === savedCoverPhotoId) {
      return null
    }
    return { kind: 'saved', photoId: coverDraft.photoId }
  }
  const newFileIndex = newDrafts.indexOf(coverDraft)
  return { kind: 'new', newFileIndex }
}
