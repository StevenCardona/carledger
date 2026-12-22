import { VehicleDetailScreen } from '@/modules/vehicles/screens/VehicleDetailScreen'

interface VehicleDetailPageProps {
  params: Promise<{ id: string }>
  /** `?created=1`: the vehicle was just saved; its "¡Listo!" dialog opens. */
  searchParams: Promise<{ created?: string | string[] }>
}

export default async function VehicleDetailPage({ params, searchParams }: VehicleDetailPageProps) {
  const { id } = await params
  const { created } = await searchParams
  const isJustCreated = created !== undefined

  return <VehicleDetailScreen vehicleId={id} isJustCreated={isJustCreated} />
}
