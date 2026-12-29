'use client'

import {
  ArrowLeft,
  BadgeCheck,
  Banknote,
  BriefcaseBusiness,
  CalendarDays,
  Fuel,
  Gauge,
  IdCard,
  ShieldCheck,
  UserRound,
} from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { formatCop } from '@/shared/utils/formatCop'
import { formatKm } from '@/shared/utils/formatKm'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import { shortenName } from '@/shared/utils/shortenName'
import { MetaItem } from './MetaItem'
import { RestrictionBadge } from './RestrictionBadge'
import { VehicleActionsMenu } from './VehicleActionsMenu'

interface VehicleIdentityCardProps {
  vehicle: VehicleDetail
  modalityName: string
  onEdit: () => void
  onUpdateKm: () => void
  onEditPhotos: () => void
}

/** Who this vehicle is, at a glance (wireframe 06 §1): name, plate, "Verificado", "⋯" and the fact sheet. */
export function VehicleIdentityCard({
  vehicle,
  modalityName,
  onEdit,
  onUpdateKm,
  onEditPhotos,
}: VehicleIdentityCardProps) {
  const t = useTranslations()
  const vehicleName = `${vehicle.makeName} ${vehicle.lineName}`
  const ownerKey = readOwnerKey(vehicle.isInUserName)
  const purchaseMonth = readPurchaseMonth(vehicle)
  const purchaseHelp =
    purchaseMonth === null || vehicle.estimatedValue === null || vehicle.purchasePrice === null
      ? t('vehicleDetail.facts.purchaseHelpNoValue')
      : t('vehicleDetail.facts.purchaseHelp', {
          price: formatCop(vehicle.purchasePrice),
          date: purchaseMonth,
          value: formatCop(vehicle.estimatedValue),
        })
  const mainDriver = vehicle.assignedPeople.find((person) => {
    return person.role === 'MainDriver'
  })

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="flex flex-wrap items-center gap-3">
        <Button asChild variant="ghost" size="icon" className="-ml-2">
          <Link href="/vehicles" aria-label={t('vehicleDetail.back')}>
            <ArrowLeft aria-hidden="true" />
          </Link>
        </Button>
        <h1 className="text-h1">{vehicleName}</h1>
        <VehiclePlate
          plate={vehicle.plate}
          city={vehicle.municipalityName}
          isPublic={vehicle.service === 'Public'}
          size="md"
        />
        <div className="ml-auto flex items-center gap-2">
          <RestrictionBadge vehicleId={vehicle.id} />
          <span className="inline-flex items-center gap-1 rounded-full bg-success-soft px-2.5 py-0.5 text-caption font-semibold text-success-text">
            <BadgeCheck className="size-3.5" aria-hidden="true" />
            {t('vehicles.verified')}
          </span>
          <VehicleActionsMenu
            vehicleId={vehicle.id}
            onEdit={onEdit}
            onUpdateKm={onUpdateKm}
            onEditPhotos={onEditPhotos}
          />
        </div>
      </div>
      <div className="mt-4 grid grid-cols-2 gap-x-4 gap-y-3.5 lg:grid-cols-4">
        <MetaItem icon={CalendarDays} label={t('vehicleDetail.facts.year')} value={String(vehicle.year)} />
        <MetaItem icon={Gauge} label={t('vehicleDetail.facts.km')} value={formatKm(vehicle.currentKm)} />
        <MetaItem
          icon={UserRound}
          label={t('vehicleDetail.facts.driver')}
          value={mainDriver === undefined ? t('vehicleDetail.facts.noDriver') : shortenName(mainDriver.fullName)}
        />
        <MetaItem
          icon={BriefcaseBusiness}
          label={t('vehicleDetail.facts.modality')}
          value={modalityName}
          help={t('vehicleDetail.facts.modalityHelp')}
        />
        <MetaItem
          icon={ShieldCheck}
          label={t('vehicleDetail.facts.service')}
          value={t(`serviceTypes.${vehicle.service}`)}
          help={t('vehicleDetail.facts.serviceHelp')}
        />
        <MetaItem icon={Fuel} label={t('vehicleDetail.facts.fuel')} value={t(`fuelTypes.${vehicle.fuel}`)} />
        <MetaItem
          icon={IdCard}
          label={t('vehicleDetail.facts.owner')}
          value={t(`vehicleDetail.facts.${ownerKey}`)}
          help={t('vehicleDetail.facts.ownerHelp')}
        />
        <MetaItem
          icon={Banknote}
          label={t('vehicleDetail.facts.purchase')}
          value={
            vehicle.purchasePrice === null ? t('vehicleDetail.facts.noPurchase') : formatCop(vehicle.purchasePrice)
          }
          help={purchaseHelp}
        />
      </div>
    </section>
  )
}

function readOwnerKey(isInUserName: boolean | null): 'unknown' | 'inUserName' | 'notInUserName' {
  if (isInUserName === null) {
    return 'unknown'
  }
  if (isInUserName) {
    return 'inUserName'
  }
  return 'notInUserName'
}

/** "junio 2023" for the value tooltip (KB §10); null without a purchase date. */
function readPurchaseMonth(vehicle: VehicleDetail): string | null {
  if (vehicle.purchaseDate === null) {
    return null
  }
  const [year, month] = vehicle.purchaseDate.split('-').map(Number)
  return formatMonthYear(year, month).toLowerCase()
}
