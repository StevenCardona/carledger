import { useQuery } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { searchWorkshops } from '../../apis/maintenanceApi'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

const searchDelayMs = 300

/** The account's workshops whose name contains what the user types, asked once they stop typing. */
export function useWorkshopSearch(query: string) {
  const [searchedQuery, setSearchedQuery] = useState('')

  useEffect(() => {
    const timeoutId = window.setTimeout(() => {
      setSearchedQuery(query.trim())
    }, searchDelayMs)
    return () => {
      window.clearTimeout(timeoutId)
    }
  }, [query])

  return useQuery({
    queryKey: vehicleQueryKeys.workshops(searchedQuery),
    queryFn: ({ signal }) => {
      return searchWorkshops(searchedQuery, signal)
    },
  })
}
