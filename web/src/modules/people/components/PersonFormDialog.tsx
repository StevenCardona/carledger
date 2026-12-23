'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { Camera, ChevronDown, IdCard, Phone, UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Label } from '@/components/ui/label'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { NativeSelect } from '@/shared/components/NativeSelect'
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
  const [areDetailsOpen, setAreDetailsOpen] = useState(person !== null)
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
      <DialogContent className="max-h-[90dvh] overflow-y-auto sm:max-w-xl">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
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
            <form id="person-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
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
              <TextField
                id="person-full-name"
                label={t('fullName')}
                icon={UserRound}
                placeholder={t('fullNamePlaceholder')}
                errorMessage={validationMessage(errors.fullName?.message)}
                {...form.register('fullName')}
              />
              <div className="flex flex-col gap-1.5">
                <span id="person-role" className="text-sm font-medium">
                  {t('role')}
                </span>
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
                icon={Phone}
                inputMode="tel"
                placeholder={t('optional')}
                {...form.register('phone')}
              />
              <Button
                type="button"
                variant="link"
                className="self-start px-0"
                aria-expanded={areDetailsOpen}
                onClick={() => {
                  setAreDetailsOpen(!areDetailsOpen)
                }}
              >
                {t('details')}
                <ChevronDown className={areDetailsOpen ? 'rotate-180' : ''} aria-hidden="true" />
              </Button>
              {areDetailsOpen && (
                <div className="flex flex-col gap-4">
                  <div className="grid gap-4 sm:grid-cols-2">
                    <div className="flex flex-col gap-1.5">
                      <Label htmlFor="person-document-type-select">{t('documentType')}</Label>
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
                      icon={IdCard}
                      inputMode="numeric"
                      autoComplete="off"
                      {...form.register('documentNumber')}
                    />
                  </div>
                  <TextField
                    id="person-licence-number"
                    label={t('licenceNumber')}
                    autoComplete="off"
                    {...form.register('licenceNumber')}
                  />
                  <LicenceCategoriesField control={form.control} register={form.register} />
                  <TextField id="person-note" label={t('note')} {...form.register('note')} />
                </div>
              )}
            </form>
            <DialogFooter>
              <Button type="button" variant="outline" onClick={onClose}>
                {tCommon('cancel')}
              </Button>
              <Button type="submit" form="person-form" disabled={saveMutation.isPending}>
                {saveMutation.isPending && front !== null ? t('reading') : t('save')}
              </Button>
            </DialogFooter>
          </>
        )}
      </DialogContent>
    </Dialog>
  )
}
