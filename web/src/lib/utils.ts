import { createCn } from 'cn/config'

/**
 * Joins Tailwind classes; the last one wins. The type scale of globals.css is declared as font sizes: without it,
 * `text-caption` counts as a colour and removes the real one (`text-primary`).
 */
export const cn = createCn({
  extend: {
    classGroups: {
      'font-size': [{ text: ['h1', 'h2', 'h3', 'body', 'caption', 'number'] }],
    },
  },
})
