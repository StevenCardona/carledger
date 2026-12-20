import { CloudOff } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'

interface ErrorStateProps {
  /** The API's Spanish `detail` when there is one; a friendly default otherwise. */
  message?: string
  onRetry?: () => void
}

/** A page that could not load, with a way to try again. */
export function ErrorState({ message, onRetry }: ErrorStateProps) {
  const t = useTranslations()

  return (
    <section
      role="alert"
      className="flex flex-col items-center gap-2 rounded-xl bg-card px-4 py-12 text-center shadow-card"
    >
      <CloudOff className="size-10 text-destructive" aria-hidden="true" />
      <h2 className="font-semibold text-foreground">{t('states.errorTitle')}</h2>
      <p className="max-w-md text-muted-foreground">{message ?? t('states.errorDescription')}</p>
      {onRetry !== undefined && (
        <Button variant="outline" className="mt-2" onClick={onRetry}>
          {t('common.retry')}
        </Button>
      )}
    </section>
  )
}
