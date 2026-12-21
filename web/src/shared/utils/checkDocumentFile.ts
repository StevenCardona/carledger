import { documentFileTypes } from '@/shared/constants/documentFileTypes'
import { limits } from '@/shared/constants/limits'

/** Key under `documentCapture` in messages for a file the API would refuse, or null when it can be sent. */
export type DocumentFileProblem = 'invalidType' | 'tooLarge'

/** Checks type and size before uploading; the API checks the content again. */
export function checkDocumentFile(file: File): DocumentFileProblem | null {
  const isKnownType = documentFileTypes.some((fileType) => {
    return fileType === file.type
  })
  if (!isKnownType) {
    return 'invalidType'
  }
  if (file.size > limits.documentFileMaxBytes) {
    return 'tooLarge'
  }
  return null
}
