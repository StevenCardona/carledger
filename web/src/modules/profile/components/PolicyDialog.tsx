'use client'

import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'

interface PolicyDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
}

const policySections = [
  { titleKey: 'dataTitle', textKey: 'dataText' },
  { titleKey: 'purposeTitle', textKey: 'purposeText' },
  { titleKey: 'thirdPartiesTitle', textKey: 'thirdPartiesText' },
  { titleKey: 'rightsTitle', textKey: 'rightsText' },
] as const

/** The data policy (Ley 1581 de 2012, KB §15) the user accepts in onboarding and can read again in the profile. */
export function PolicyDialog({ open, onOpenChange }: PolicyDialogProps) {
  const t = useTranslations('policy')

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-xl">
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
        </DialogHeader>
        <div className="flex max-h-[60dvh] flex-col gap-4 overflow-y-auto">
          {policySections.map((section) => {
            return (
              <section key={section.titleKey} className="flex flex-col gap-1">
                <h3 className="font-semibold">{t(section.titleKey)}</h3>
                <p className="text-muted-foreground">{t(section.textKey)}</p>
              </section>
            )
          })}
        </div>
        <DialogFooter>
          <Button
            onClick={() => {
              onOpenChange(false)
            }}
          >
            {t('understood')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
