import { AddVehicleScreen } from '@/modules/vehicles/screens/AddVehicleScreen'

interface NewCardPageProps {
  params: Promise<{ id: string }>
}

export default async function NewCardPage({ params }: NewCardPageProps) {
  const { id } = await params

  return <AddVehicleScreen replacedVehicleId={id} />
}
