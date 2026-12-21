'use client'

import { PartyPopper, Plus } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import type { CreatedVehicle } from '../../models/newVehicle'

interface VehicleAddedStepProps {
  createdVehicle: CreatedVehicle
  onAddAnother: () => void
}

/** The celebration (KB §16.1): the vehicle exists; a friendly tip when the card is in someone else's name. */
export function VehicleAddedStep({ createdVehicle, onAddAnother }: VehicleAddedStepProps) {
  const t = useTranslations('addVehicle.done')

  return (
    <section className="flex flex-col items-center gap-4 rounded-xl bg-card px-4 py-10 text-center shadow-card">
      <PartyPopper className="size-12 text-primary" aria-hidden="true" />
      <h2 className="text-h2">{t('title', { vehicle: createdVehicle.lineName })}</h2>
      <p className="max-w-md text-muted-foreground">{t('description')}</p>
      {!createdVehicle.isInUserName && (
        <p className="max-w-md rounded-lg bg-info-soft p-3 text-caption text-info-text">{t('transferTip')}</p>
      )}
      <div className="mt-2 flex flex-col gap-2 sm:flex-row">
        <Button type="button" variant="outline" onClick={onAddAnother}>
          <Plus aria-hidden="true" />
          {t('addAnother')}
        </Button>
        <Button asChild>
          <Link href="/vehicles">{t('seeVehicles')}</Link>
        </Button>
      </div>
    </section>
  )
}
