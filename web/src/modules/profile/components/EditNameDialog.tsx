'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useForm } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { editNameSchema, type EditNameValues } from '../schemas/editNameSchema'

interface EditNameDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  currentName: string
  isSaving: boolean
  onSave: (fullName: string) => void
}

/** "Editar mis datos": change the name shown in the app. */
export function EditNameDialog({ open, onOpenChange, currentName, isSaving, onSave }: EditNameDialogProps) {
  const t = useTranslations()
  const validationMessage = useValidationMessage()
  const form = useForm<EditNameValues>({
    resolver: zodResolver(editNameSchema),
    values: { fullName: currentName },
  })
  const nameError = form.formState.errors.fullName?.message

  const handleSubmit = form.handleSubmit((values) => {
    onSave(values.fullName)
  })

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <form onSubmit={handleSubmit} className="flex flex-col gap-4" noValidate>
          <DialogHeader>
            <DialogTitle>{t('profile.editTitle')}</DialogTitle>
            <RequiredNote />
          </DialogHeader>
          <TextField
            id="edit-full-name"
            label={t('onboarding.nameLabel')}
            requirement="required"
            icon={UserRound}
            autoComplete="name"
            errorMessage={validationMessage(nameError)}
            {...form.register('fullName')}
          />
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => {
                onOpenChange(false)
              }}
            >
              {t('common.cancel')}
            </Button>
            <Button type="submit" isLoading={isSaving} loadingLabel={t('common.saving')}>
              {t('common.save')}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
