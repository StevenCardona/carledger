import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'

interface LoadingStateProps {
  /** How many placeholder cards to show. */
  cardCount?: number
}

/** Skeleton cards while a page loads; screen readers hear "Cargando…". */
export function LoadingState({ cardCount = 3 }: LoadingStateProps) {
  const t = useTranslations('common')
  const cardKeys = Array.from({ length: cardCount }, (_, index) => {
    return `loading-card-${index}`
  })

  return (
    <div role="status" className="flex flex-col gap-4">
      <span className="sr-only">{t('loading')}</span>
      {cardKeys.map((cardKey) => {
        return <Skeleton key={cardKey} className="h-24 rounded-xl" />
      })}
    </div>
  )
}
