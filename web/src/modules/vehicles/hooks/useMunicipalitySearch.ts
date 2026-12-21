import { useQuery } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { searchMunicipalities } from '../apis/catalogApi'
import { vehicleQueryKeys } from './vehicleQueryKeys'

const searchDelayMs = 300
const minimumQueryLength = 2

/** Municipalities matching what the user types, asked once they stop typing for a moment. */
export function useMunicipalitySearch(query: string) {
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
    queryKey: vehicleQueryKeys.municipalities(searchedQuery),
    queryFn: ({ signal }) => {
      return searchMunicipalities(searchedQuery, signal)
    },
    enabled: searchedQuery.length >= minimumQueryLength,
    staleTime: Infinity,
  })
}
