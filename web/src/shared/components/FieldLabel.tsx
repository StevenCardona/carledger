'use client'

import { useTranslations } from 'next-intl'
import type { ComponentProps } from 'react'
import { Label } from '@/components/ui/label'
import { cn } from '@/lib/utils'
import type { FieldRequirement } from '@/shared/models/fieldRequirement'

interface FieldLabelProps extends ComponentProps<typeof Label> {
  /** Left out when the field is not for the user to fill (locked by the card, read only). */
  requirement?: FieldRequirement
}

/** The label of a form field with its mark: a red "*" when it must be filled, "(opcional)" when not (D-40). */
export function FieldLabel({ requirement, className, children, ...labelProps }: FieldLabelProps) {
  const t = useTranslations('common')

  return (
    // Text flow instead of flex: on two lines the mark stays right after the last word.
    <Label className={cn('block [&_svg]:inline', className)} {...labelProps}>
      {children}{' '}
      {requirement === 'required' && (
        <span className="text-destructive-text" aria-hidden="true">
          *
        </span>
      )}
      {requirement === 'optional' && <span className="font-normal text-muted-foreground">{t('optionalMark')}</span>}
    </Label>
  )
}
