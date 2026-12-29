'use client'

import { ArrowRight, CarFront } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import { formatCop } from '@/shared/utils/formatCop'
import { resultToneColours } from '../constants/resultToneColours'
import type { VehicleMonth } from '../models/dashboardSummary'
import { describeMonthResult } from '../utils/describeMonthResult'
import { scaleRankBars } from '../utils/scaleRankBars'

interface VehicleRankingProps {
  vehicles: VehicleMonth[]
  monthName: string
}

const barColours = { good: 'bg-success', bad: 'bg-destructive', neutral: 'bg-muted-foreground/40' }

/** "¿Cuál vehículo te deja más?": every vehicle by what it left over this month. */
export function VehicleRanking({ vehicles, monthName }: VehicleRankingProps) {
  const t = useTranslations('home.ranking')
  const tResult = useTranslations('home.resultWords')
  const barWidths = scaleRankBars(vehicles)

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
        <h2 className="text-h3">{t('title', { month: monthName })}</h2>
        <Link href="/vehicles" className="inline-flex items-center gap-1 text-caption font-semibold text-primary">
          {t('seeVehicles')}
          <ArrowRight className="size-4" aria-hidden="true" />
        </Link>
      </div>
      {vehicles.map((vehicle, vehicleIndex) => {
        const result = describeMonthResult(vehicle.received, vehicle.spent, vehicle.result.kind)
        return (
          <Link
            key={vehicle.vehicleId}
            href={`/vehicles/${vehicle.vehicleId}`}
            className="group grid grid-cols-[minmax(0,1fr)_auto] items-center gap-3 border-t py-3 first-of-type:border-t-0 first-of-type:pt-0 sm:grid-cols-[minmax(0,1.2fr)_minmax(0,1fr)_150px]"
          >
            <div className="flex min-w-0 items-center gap-3">
              <span className="flex size-11 shrink-0 items-center justify-center rounded-lg bg-muted text-muted-foreground">
                <CarFront className="size-5" aria-hidden="true" />
              </span>
              <div className="flex min-w-0 flex-col items-start gap-1">
                <span className="max-w-full truncate font-semibold group-hover:text-primary">
                  {vehicle.makeName} {vehicle.lineName}
                </span>
                <VehiclePlate
                  plate={vehicle.plate}
                  city={vehicle.municipalityName}
                  isPublic={vehicle.service === 'Public'}
                />
              </div>
            </div>
            <div className="h-2.5 overflow-hidden rounded-full bg-background max-sm:hidden" aria-hidden="true">
              <div
                className={cn('h-full rounded-full', barColours[result.tone])}
                style={{ width: `${barWidths[vehicleIndex]}%` }}
              />
            </div>
            <div
              className={cn(
                'flex flex-col items-end font-bold whitespace-nowrap tabular-nums',
                resultToneColours[result.tone],
              )}
            >
              {formatCop(vehicle.leftOver, { signed: true })}
              <span className="text-caption font-normal text-muted-foreground">{tResult(result.word)}</span>
            </div>
          </Link>
        )
      })}
    </section>
  )
}
