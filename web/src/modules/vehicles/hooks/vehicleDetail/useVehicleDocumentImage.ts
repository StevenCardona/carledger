import { useQuery } from '@tanstack/react-query'
import { getVehicleDocumentImage } from '../../apis/vehicleDetailApi'
import type { DocumentSide } from '../../models/vehicleDocument'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/** One side of a card; asked only while it is shown and never cached on disk (`no-store`). */
export function useVehicleDocumentImage(vehicleId: string, documentId: string, side: DocumentSide) {
  return useQuery({
    queryKey: vehicleQueryKeys.documentImage(vehicleId, documentId, side),
    queryFn: ({ signal }) => {
      return getVehicleDocumentImage(vehicleId, documentId, side, signal)
    },
    retry: false,
  })
}
