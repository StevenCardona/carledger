import { VehicleListScreen } from '@/modules/vehicles/screens/VehicleListScreen'

interface VehiclesPageProps {
  /** `?created=<id>`: the vehicle just saved, shown with its "¡Listo!" dialog. */
  searchParams: Promise<{ created?: string | string[] }>
}

export default async function VehiclesPage({ searchParams }: VehiclesPageProps) {
  const { created } = await searchParams
  const createdVehicleId = typeof created === 'string' ? created : null

  return <VehicleListScreen createdVehicleId={createdVehicleId} />
}
