interface VehicleChipProps {
  vehicle: { makeName: string; lineName: string; plate: string }
}

/** "HONDA CB 160F · EVK82F": which vehicle a dialog is about (KB §14: always name + plate). */
export function VehicleChip({ vehicle }: VehicleChipProps) {
  return (
    <span className="self-start rounded-full bg-primary px-3 py-1 text-caption font-semibold text-primary-foreground">
      {vehicle.makeName} {vehicle.lineName} · {vehicle.plate}
    </span>
  )
}
