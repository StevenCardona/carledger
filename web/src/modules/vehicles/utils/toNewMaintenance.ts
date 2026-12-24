import type { NewMaintenance } from '../models/maintenance'
import type { MaintenanceValues } from '../schemas/maintenanceSchema'

/** The API body: the "Otro" description goes only on the types that need it; empty texts become null. */
export function toNewMaintenance(values: MaintenanceValues, typeIdsNeedingDescription: string[]): NewMaintenance {
  const description = values.otherDescription.trim()
  return {
    items: values.typeIds.map((typeId) => {
      const needsDescription = typeIdsNeedingDescription.includes(typeId)
      return { maintenanceTypeId: typeId, otherDescription: needsDescription ? description : null }
    }),
    totalCost: Number(values.totalCost),
    km: values.km === '' ? null : Number(values.km),
    date: values.date === '' ? null : values.date,
    workshopName: values.workshopName.trim() === '' ? null : values.workshopName.trim(),
    partsCost: values.partsCost === '' ? null : Number(values.partsCost),
    laborCost: values.laborCost === '' ? null : Number(values.laborCost),
    durationHours: values.durationHours === '' ? null : Number(values.durationHours.replace(',', '.')),
    isCorrective: values.isCorrective,
    note: values.note.trim() === '' ? null : values.note.trim(),
  }
}
