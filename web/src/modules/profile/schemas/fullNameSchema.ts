import { z } from 'zod'
import { limits } from '@/shared/constants/limits'

/** The user's name as the API takes it (`profile.name_required`, `profile.name_too_long`). Errors are `validation` keys. */
export const fullNameSchema = z
  .string()
  .trim()
  .min(1, { error: 'nameRequired' })
  .max(limits.fullNameMaxLength, { error: 'nameTooLong' })
