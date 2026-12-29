'use client'

import { useTranslations } from 'next-intl'
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Skeleton } from '@/components/ui/skeleton'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { DocumentImage } from './DocumentImage'

/** What the dialog reads of the query of one side; each module loads its own documents. */
interface SideQuery {
  data: Blob | undefined
  isPending: boolean
  isError: boolean
}

interface DocumentImagesDialogProps {
  title: string
  uploadedAt: string
  front: SideQuery
  back: SideQuery
  onClose: () => void
}

/** Front and back of a document of a vehicle or a person. */
export function DocumentImagesDialog({ title, uploadedAt, front, back, onClose }: DocumentImagesDialogProps) {
  const t = useTranslations('documentImages')

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="sm:max-w-3xl">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          <DialogDescription>{t('uploadedOn', { date: formatDate(toBusinessDate(uploadedAt)) })}</DialogDescription>
        </DialogHeader>
        <div className="grid gap-4 sm:grid-cols-2">
          <DocumentSide query={front} label={t('front')} errorText={t('imageError')} />
          <DocumentSide query={back} label={t('back')} errorText={t('noBack')} />
        </div>
      </DialogContent>
    </Dialog>
  )
}

interface DocumentSideProps {
  query: SideQuery
  label: string
  errorText: string
}

function DocumentSide({ query, label, errorText }: DocumentSideProps) {
  return (
    <figure className="flex flex-col gap-2">
      <figcaption className="text-caption font-semibold text-muted-foreground">{label}</figcaption>
      <div className="flex aspect-[3/2] items-center justify-center overflow-hidden rounded-xl bg-muted">
        {query.isPending && <Skeleton className="size-full" />}
        {query.isError && <span className="p-4 text-center text-caption text-muted-foreground">{errorText}</span>}
        {query.data !== undefined && <DocumentImage image={query.data} alt={label} />}
      </div>
    </figure>
  )
}
