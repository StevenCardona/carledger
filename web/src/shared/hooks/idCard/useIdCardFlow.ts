import { useState } from 'react'
import type { IdCard } from '@/shared/models/idCard'
import type { IdCardReviewValues } from '@/shared/schemas/idCardReviewSchema'
import { useConfirmIdCard } from './useConfirmIdCard'
import { useUploadIdCard } from './useUploadIdCard'

/**
 * Upload → AI reading → the user checks the fields → confirm (api-reference, User's cédula).
 * Holds the photos and the reading between the two steps of the cédula dialog.
 */
export function useIdCardFlow() {
  const [front, setFront] = useState<File | null>(null)
  const [back, setBack] = useState<File | null>(null)
  const [reading, setReading] = useState<IdCard | null>(null)
  const uploadMutation = useUploadIdCard()
  const confirmMutation = useConfirmIdCard()

  const read = async () => {
    // Both sides are required (user decision, FE-03).
    if (front === null || back === null) {
      return
    }
    const idCardReading = await uploadMutation.mutateAsync({ front, back })
    setReading(idCardReading)
  }

  const confirm = async (reviewedFields: IdCardReviewValues) => {
    if (reading === null) {
      return
    }
    await confirmMutation.mutateAsync({ documentId: reading.documentId, confirmation: reviewedFields })
  }

  const backToPhotos = () => {
    setReading(null)
  }

  const reset = () => {
    setFront(null)
    setBack(null)
    setReading(null)
    uploadMutation.reset()
    confirmMutation.reset()
  }

  return {
    front,
    back,
    reading,
    setFront,
    setBack,
    read,
    confirm,
    backToPhotos,
    reset,
    isReading: uploadMutation.isPending,
    readError: uploadMutation.error,
    isConfirming: confirmMutation.isPending,
    confirmError: confirmMutation.error,
  }
}

export type IdCardFlow = ReturnType<typeof useIdCardFlow>
