interface FieldErrorProps {
  id: string
  message: string | undefined
}

/** The error under a form field; the field points to it with `aria-describedby`. */
export function FieldError({ id, message }: FieldErrorProps) {
  if (message === undefined) {
    return null
  }
  return (
    <p id={id} role="alert" className="text-caption text-destructive-text">
      {message}
    </p>
  )
}
