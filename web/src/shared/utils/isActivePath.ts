/** Whether a menu item is the current section: `/` only on Inicio itself, others also on their sub-pages. */
export function isActivePath(currentPath: string, itemHref: string): boolean {
  if (itemHref === '/') {
    return currentPath === '/'
  }
  return currentPath === itemHref || currentPath.startsWith(`${itemHref}/`)
}
