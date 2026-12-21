'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { useTranslations } from 'next-intl'
import { useForm } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'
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
          </DialogHeader>
          <div className="flex flex-col gap-2">
            <Label htmlFor="edit-full-name">{t('onboarding.nameLabel')}</Label>
            <Input
              id="edit-full-name"
              autoComplete="name"
              aria-invalid={nameError !== undefined}
              aria-describedby="edit-full-name-error"
              {...form.register('fullName')}
            />
            <FieldError id="edit-full-name-error" message={validationMessage(nameError)} />
          </div>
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
            <Button type="submit" disabled={isSaving}>
              {t('common.save')}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
