import { z } from 'zod'
import { fullNameSchema } from './fullNameSchema'

/** "Editar mis datos": only the name; the email belongs to the Clerk account. */
export const editNameSchema = z.object({
  fullName: fullNameSchema,
})

export type EditNameValues = z.infer<typeof editNameSchema>
