/** Words that belong to the next one: "de la Cruz" is a single surname. */
const nameParticles = ['de', 'del', 'la', 'las', 'los', 'y']

/**
 * First name and first surname of a person: "Carlos Andrés Restrepo Mejía" → "Carlos Restrepo". With three parts there
 * is no way to know if the second is a name or a surname ("Luis Fernando Ospina", "Pedro Pérez Gómez"): it stays whole.
 */
export function shortenName(fullName: string): string {
  const parts: string[] = []
  let pendingParticles: string[] = []
  for (const word of fullName.trim().split(/\s+/)) {
    if (nameParticles.includes(word.toLowerCase())) {
      pendingParticles.push(word)
    } else {
      parts.push([...pendingParticles, word].join(' '))
      pendingParticles = []
    }
  }
  if (parts.length <= 3) {
    return fullName.trim()
  }
  const firstSurname = parts[parts.length - 2]
  return `${parts[0]} ${firstSurname}`
}
