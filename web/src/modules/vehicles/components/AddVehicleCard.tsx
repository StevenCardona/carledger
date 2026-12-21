import { Plus } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'

/** The last card of the list (wireframe 04): another way in to Agregar vehículo. */
export function AddVehicleCard() {
  const t = useTranslations('vehicles')

  return (
    <Link
      href="/vehicles/new"
      className="flex min-h-64 flex-col items-center justify-center gap-2 rounded-xl border-2 border-dashed border-border p-6 text-center text-muted-foreground outline-none hover:border-primary hover:text-primary focus-visible:ring-3 focus-visible:ring-ring/50"
    >
      <Plus className="size-8" aria-hidden="true" />
      <span className="font-semibold">{t('addCardTitle')}</span>
      <span className="text-caption">{t('addCardDescription')}</span>
    </Link>
  )
}
