'use client'

import { useTranslations } from 'next-intl'
import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Skeleton } from '@/components/ui/skeleton'
import { ErrorState } from '@/shared/components/ErrorState'

interface LoadingDialogProps {
  /** What it is loading failed: shows the error and "Intentar de nuevo". */
  isError: boolean
  onRetry: () => void
  onClose: () => void
}

/** Opens at once when a dialog must load something first, so the tap always gets an answer. */
export function LoadingDialog({ isError, onRetry, onClose }: LoadingDialogProps) {
  const t = useTranslations()

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent aria-describedby={undefined}>
        <DialogHeader>
          <DialogTitle className={isError ? 'sr-only' : undefined}>
            {isError ? t('states.errorTitle') : t('common.loading')}
          </DialogTitle>
        </DialogHeader>
        {isError && <ErrorState onRetry={onRetry} />}
        {!isError && (
          <div className="flex flex-col gap-4" aria-hidden="true">
            <Skeleton className="h-11" />
            <Skeleton className="h-11" />
            <Skeleton className="h-11" />
          </div>
        )}
      </DialogContent>
    </Dialog>
  )
}
