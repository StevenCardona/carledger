import { z } from 'zod'

const digitsPattern = /^\d+$/

/** An optional whole number typed in a text field: empty, or only digits. */
export const optionalWholeNumber = z.string().refine(
  (text) => {
    return text.trim() === '' || digitsPattern.test(text.trim())
  },
  { error: 'wholeNumberInvalid' },
)
