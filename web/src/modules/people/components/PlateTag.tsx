interface PlateTagProps {
  plate: string
}

/** A small yellow plate when only the number is known (the list has no city or service). */
export function PlateTag({ plate }: PlateTagProps) {
  return (
    <span className="inline-flex shrink-0 items-center rounded-md border-2 border-plate-text bg-plate px-2 py-0.5 text-sm leading-none font-extrabold tracking-widest whitespace-nowrap text-plate-text">
      {plate}
    </span>
  )
}
