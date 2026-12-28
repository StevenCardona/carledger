import { useTranslations } from 'next-intl'

/** "* Obligatorio": what the red mark of `FieldLabel` means, once per form. */
export function RequiredNote() {
  const t = useTranslations('common')

  return (
    <p className="text-caption text-muted-foreground">
      <span className="font-semibold text-destructive-text" aria-hidden="true">
        *
      </span>{' '}
      {t('requiredNote')}
    </p>
  )
}
