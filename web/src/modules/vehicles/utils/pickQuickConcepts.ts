import type { ExpenseConceptCategory } from '../models/movement'

/** The everyday concepts shown as chips under the picker (wireframe 11: Peajes, Parqueadero, Multas). */
const quickConceptCodes = ['tolls', 'parking', 'traffic_fine', 'washing']

export function pickQuickConcepts(categories: ExpenseConceptCategory[]): { id: string; name: string }[] {
  const concepts = categories.flatMap((category) => {
    return category.concepts
  })
  return quickConceptCodes.flatMap((code) => {
    const concept = concepts.find((candidateConcept) => {
      return candidateConcept.code === code
    })
    if (concept === undefined) {
      return []
    }
    return [{ id: concept.id, name: concept.name }]
  })
}
