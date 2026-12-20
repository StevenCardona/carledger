/** Up to two initials for the avatar: `Steven Cardona` → `SC`; an empty name gives an empty string. */
export function getInitials(fullName: string): string {
  const words = fullName
    .trim()
    .split(/\s+/)
    .filter((word) => {
      return word.length > 0
    })
  const initials = words.slice(0, 2).map((word) => {
    return word.charAt(0).toUpperCase()
  })
  return initials.join('')
}
