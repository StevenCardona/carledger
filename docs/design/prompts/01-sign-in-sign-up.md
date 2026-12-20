# Entrar / Crear cuenta

Routes: `/sign-in`, `/sign-up`. Auth is handled by **Clerk** (KB §19) — this is the hosted Clerk sign-in/sign-up UI, restyled with our brand tokens, with an email/password field, a "Continuar con Google" button, and a link to switch between "Iniciar sesión" and "Crear cuenta". No multi-user or role copy: one person, one account.

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", a friendly Colombian app that tracks what a vehicle costs and earns. Light theme, background #F8FAFC.

Top: small rounded-square logo mark in brand blue #2563EB with a simple white car silhouette icon, next to the wordmark "CarLedger" in bold dark text (#0F172A), and the tagline "Tu vehículo, en buenas manos" in secondary gray (#475569) underneath, small caption size.

Below: a card (white, rounded 16px, soft shadow) containing a sign-in form:
- Heading "Bienvenido a CarLedger" (bold, 24px)
- Subtext "Ingresa tus datos para administrar tus vehículos" (gray, 16px)
- Text field "Correo electrónico" with a mail icon, rounded border #E2E8F0
- Text field "Contraseña" with a lock icon and an eye icon to reveal it
- A small link "¿Olvidaste tu contraseña?" in brand blue, right-aligned
- A filled primary button, full width, brand blue #2563EB, white bold text "Iniciar sesión", rounded 12px
- A thin divider with centered small text "O continúa con"
- A secondary (white, bordered) button "Google" with the Google "G" icon
- Below the card, centered text "¿No tienes cuenta? Crear cuenta" with "Crear cuenta" in brand blue bold

Keep one visible primary button. Inter font. Rounded, soft, modern, trustworthy fintech-for-everyday-people feel — not corporate or cold. No fleet/company language, this is a single personal account.
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger" sign-in, split in two halves.

Left half (gradient background, soft blue-to-white #EFF6FF to #F8FAFC): the CarLedger logo mark (rounded blue square #2563EB with white car icon) and wordmark top-left; below, a large bold headline in dark text (#0F172A), 32px: "Sabe cuánto te cuesta o te genera cada vehículo"; a subtext in gray below: "Lleva tus gastos, mantenimientos, combustible y papeles en un solo lugar, sin complicarte."; below that, two small stat preview cards side by side: one showing "Gasto del mes" with "$482.750" in bold, one showing "Ganancia del mes" with "+$1.250.000" in green with an up arrow. Keep this half calm and uncluttered.

Right half (white #FFFFFF): a centered card with two tabs at top, "Iniciar sesión" (active, brand blue underline) and "Crear cuenta" (inactive, gray); heading "Bienvenido a CarLedger" bold 24px; subtext "Ingresa tus datos para administrar tus vehículos"; labeled text field "Correo electrónico" with mail icon; labeled text field "Contraseña" with lock icon and show/hide eye icon; link "¿Olvidaste tu contraseña?" aligned right in brand blue; full-width primary button "Iniciar sesión" filled brand blue #2563EB with white bold label and a right arrow; divider "O continúa con"; secondary white bordered button with Google icon and label "Google"; small footer caption "Conexión segura" with a lock icon.

Inter font throughout, rounded 12-16px corners, soft shadows, brand blue #2563EB, success green #10B981/#22C55E accents only on money/positive numbers. Friendly, warm, approachable — designed so an older, non-technical person feels comfortable, not an enterprise SaaS tool.
```
