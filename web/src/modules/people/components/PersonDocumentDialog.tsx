'use client'

import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useUploadPersonDocument } from '../hooks/useUploadPersonDocument'
import type { DocumentDifference, UploadedDocumentType } from '../models/personDetail'
import { DocumentDifferences } from './DocumentDifferences'
import { DocumentPhotoPicker } from './DocumentPhotoPicker'

interface PersonDocumentDialogProps {
  personId: string
  initialType: UploadedDocumentType
  onClose: () => void
}

/** "Subir cédula o licencia": the AI reads it and fills what is empty; differences are shown, never blocking. */
export function PersonDocumentDialog({ personId, initialType, onClose }: PersonDocumentDialogProps) {
  const t = useTranslations('people.photo')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const uploadMutation = useUploadPersonDocument(personId)
  const [type, setType] = useState<UploadedDocumentType>(initialType)
  const [front, setFront] = useState<File | null>(null)
  const [back, setBack] = useState<File | null>(null)
  const [differences, setDifferences] = useState<DocumentDifference[] | null>(null)

  const upload = async () => {
    if (front === null) {
      return
    }
    try {
      const result = await uploadMutation.mutateAsync({ type, front, back })
      toast.success(t('saved'))
      if (result.differences.length === 0) {
        onClose()
        return
      }
      setDifferences(result.differences)
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="max-h-[90dvh] overflow-y-auto sm:max-w-xl">
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
        </DialogHeader>
        {differences !== null && <DocumentDifferences differences={differences} />}
        {differences === null && (
          <DocumentPhotoPicker
            type={type}
            front={front}
            back={back}
            onTypeChange={setType}
            onFrontChange={setFront}
            onBackChange={setBack}
            disabled={uploadMutation.isPending}
          />
        )}
        <DialogFooter>
          {differences !== null && (
            <Button type="button" onClick={onClose}>
              {tCommon('continue')}
            </Button>
          )}
          {differences === null && (
            <>
              <Button type="button" variant="outline" onClick={onClose}>
                {tCommon('cancel')}
              </Button>
              <Button
                type="button"
                disabled={front === null}
                isLoading={uploadMutation.isPending}
                loadingLabel={t('reading')}
                onClick={upload}
              >
                {t('upload')}
              </Button>
            </>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
