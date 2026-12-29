'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { Camera, IdCard, NotebookPen, Phone, UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogBody, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { useSavePerson, type SavedPerson } from '../hooks/useSavePerson'
import type { DocumentDifference, PersonDetail, UploadedDocumentType } from '../models/personDetail'
import { personFormSchema, type PersonFormValues } from '../schemas/personFormSchema'
import { toPersonFormValues, toPersonInput } from '../utils/toPersonInput'
import { DocumentDifferences } from './DocumentDifferences'
import { DocumentPhotoPicker } from './DocumentPhotoPicker'
import { LicenceCategoriesField } from './LicenceCategoriesField'

interface PersonFormDialogProps {
  /** Null adds a new person. */
  person: PersonDetail | null
  onClose: () => void
  onSaved: (person: PersonDetail) => void
}

const documentTypes = ['CitizenshipCard', 'ForeignerCard', 'Passport', 'TaxId'] as const

/** "Agregar persona" / "Editar datos" (wireframe 07a): name, role, phone; photo and details are optional. */
export function PersonFormDialog({ person, onClose, onSaved }: PersonFormDialogProps) {
  const t = useTranslations('people.form')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const saveMutation = useSavePerson()
  const form = useForm<PersonFormValues>({
    resolver: zodResolver(personFormSchema),
    defaultValues: toPersonFormValues(person),
  })
  const errors = form.formState.errors
  const [isPhotoOpen, setIsPhotoOpen] = useState(false)
  const [photoType, setPhotoType] = useState<UploadedDocumentType>('IdentityCard')
  const [front, setFront] = useState<File | null>(null)
  const [back, setBack] = useState<File | null>(null)
  const [savedWithDifferences, setSavedWithDifferences] = useState<{
    person: PersonDetail
    differences: DocumentDifference[]
  } | null>(null)

  const finish = (saved: SavedPerson) => {
    if (saved.photoError !== null) {
      toast.error(t('photoFailed', { reason: apiErrorMessage(saved.photoError) }))
    } else {
      toast.success(t('saved'))
    }
    if (saved.differences.length > 0) {
      setSavedWithDifferences({ person: saved.person, differences: saved.differences })
      return
    }
    onSaved(saved.person)
  }

  const save = async (values: PersonFormValues) => {
    const photos = front === null ? null : { type: photoType, front, back }
    try {
      const saved = await saveMutation.mutateAsync({
        personId: person?.id ?? null,
        input: toPersonInput(values),
        photos,
      })
      finish(saved)
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  const title = person === null ? t('addTitle') : t('editTitle')

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent aria-describedby={undefined} className="sm:max-w-3xl">
        <DialogHeader className="flex-row flex-wrap items-center gap-x-4 pr-10">
          <DialogTitle>{title}</DialogTitle>
          {savedWithDifferences === null && <RequiredNote />}
        </DialogHeader>
        {savedWithDifferences !== null && (
          <>
            <DocumentDifferences differences={savedWithDifferences.differences} />
            <DialogFooter>
              <Button
                type="button"
                onClick={() => {
                  onSaved(savedWithDifferences.person)
                }}
              >
                {tCommon('continue')}
              </Button>
            </DialogFooter>
          </>
        )}
        {savedWithDifferences === null && (
          <>
            <DialogBody>
              <form
                id="person-form"
                className="grid grid-cols-1 items-start gap-x-6 gap-y-5 sm:grid-cols-2"
                onSubmit={form.handleSubmit(save)}
                noValidate
              >
                <div className="sm:col-span-2">
                  {!isPhotoOpen && (
                    <div className="flex flex-wrap items-center justify-between gap-3 rounded-xl bg-info-soft p-4 text-info-text">
                      <div>
                        <strong>{t('photoTitle')}</strong>
                        <p className="text-caption">{t('photoDescription')}</p>
                      </div>
                      <Button
                        type="button"
                        size="sm"
                        variant="secondary"
                        onClick={() => {
                          setIsPhotoOpen(true)
                        }}
                      >
                        <Camera aria-hidden="true" />
                        {t('takePhoto')}
                      </Button>
                    </div>
                  )}
                  {isPhotoOpen && (
                    <DocumentPhotoPicker
                      type={photoType}
                      front={front}
                      back={back}
                      onTypeChange={setPhotoType}
                      onFrontChange={setFront}
                      onBackChange={setBack}
                      disabled={saveMutation.isPending}
                    />
                  )}
                </div>
                <TextField
                  id="person-full-name"
                  label={t('fullName')}
                  requirement="required"
                  icon={UserRound}
                  placeholder={t('fullNamePlaceholder')}
                  errorMessage={validationMessage(errors.fullName?.message)}
                  {...form.register('fullName')}
                />
                <div className="flex flex-col gap-2">
                  <FieldLabel id="person-role" requirement="required">
                    {t('role')}
                  </FieldLabel>
                  <Controller
                    control={form.control}
                    name="role"
                    render={({ field }) => {
                      return (
                        <ChoiceChips
                          labelledBy="person-role"
                          value={field.value}
                          options={[
                            { value: 'Driver', label: t('roles.Driver') },
                            { value: 'Helper', label: t('roles.Helper') },
                          ]}
                          onChange={field.onChange}
                        />
                      )
                    }}
                  />
                </div>
                <TextField
                  id="person-phone"
                  label={t('phone')}
                  requirement="optional"
                  icon={Phone}
                  inputMode="tel"
                  {...form.register('phone')}
                />
                <div className="flex flex-col gap-2">
                  <FieldLabel htmlFor="person-document-type-select" requirement="optional">
                    {t('documentType')}
                  </FieldLabel>
                  <NativeSelect id="person-document-type-select" {...form.register('documentType')}>
                    <option value="">{t('noDocumentType')}</option>
                    {documentTypes.map((documentType) => {
                      return (
                        <option key={documentType} value={documentType}>
                          {t(`documentTypes.${documentType}`)}
                        </option>
                      )
                    })}
                  </NativeSelect>
                </div>
                <TextField
                  id="person-document-number"
                  label={t('documentNumber')}
                  requirement="optional"
                  icon={IdCard}
                  inputMode="numeric"
                  autoComplete="off"
                  {...form.register('documentNumber')}
                />
                <TextField
                  id="person-licence-number"
                  label={t('licenceNumber')}
                  requirement="optional"
                  icon={IdCard}
                  autoComplete="off"
                  {...form.register('licenceNumber')}
                />
                <LicenceCategoriesField control={form.control} register={form.register} />
                <TextField
                  id="person-note"
                  label={t('note')}
                  requirement="optional"
                  icon={NotebookPen}
                  {...form.register('note')}
                />
              </form>
            </DialogBody>
            <DialogFooter>
              <Button type="button" variant="outline" onClick={onClose}>
                {tCommon('cancel')}
              </Button>
              <Button
                type="submit"
                form="person-form"
                isLoading={saveMutation.isPending}
                loadingLabel={front === null ? tCommon('saving') : t('reading')}
              >
                {t('save')}
              </Button>
            </DialogFooter>
          </>
        )}
      </DialogContent>
    </Dialog>
  )
}
