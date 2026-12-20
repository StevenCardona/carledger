# Conductores y ayudantes

Routes: `/people`, `/people/[id]`. People who drive or help with a vehicle (KB §9) — not app users (drivers don't log in, KB §9). Optional ID/license photo. Includes the fixed "Cliente ocasional" person that can't be deleted (KB §9).

## List — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", "Conductores y ayudantes" list. Light background #F8FAFC, Inter font, bottom tab bar visible.

Top: title "Conductores y ayudantes" bold 22px, subtext gray "3 personas registradas". A circular brand-blue "+" button top-right.

Below: a list of person cards (white, rounded 16px, soft shadow):
- Card 1: circular avatar with initials "CR" on a light blue background; name "Carlos Ramírez" bold; caption "Conductor · Toyota Corolla · ABC-123"; a small green dot + "Activo" caption; right side a small saldo chip "Te debe $180.000" in green.
- Card 2: avatar "JP"; name "Jhon Pérez"; caption "Ayudante · Chevrolet NHR · TLM-302"; a small amber pill "Licencia vence en 20 días".
- Card 3 (the fixed generic client, visually distinct, slightly muted): avatar with a generic person icon instead of initials; name "Cliente ocasional" in italics or with a small "fijo" caption; small gray caption "Se usa para alquileres o viajes puntuales sin registrar a alguien"; no "⋯" delete option shown on this one (it can't be removed).

Bottom: 5-item nav bar, "Conductores" shown as the active icon in the tab bar example (if the product nav uses this slot) or accessible from a menu — keep consistent with the sidebar items listed in the other screens (Inicio, Vehículos, +, Lo que viene, Perfil); treat this screen as reached from "Lo que viene" overflow or a secondary nav if the bottom bar only has 5 slots.
```

## Detail — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger", a person's detail page ("Conductores y ayudantes"), with the dark sidebar on the left (Inicio, Mis vehículos, Lo que viene, Conductores (active), Ayuda).

Content area (#F8FAFC, padding 24px):
- Breadcrumb "Conductores / Carlos Ramírez"; header row: large avatar circle with initials "CR", name "Carlos Ramírez" bold 24px, a green "Activo" status pill, phone caption "300 123 4567"; right side a secondary button "Editar" and a "⋯" menu ("Inhabilitar").
- Row of info cards: "Documento" "CC 1.020.304.050 ✓ verificado con foto"; "Licencia" "C1 · vence 14 ago 2027" with a small green check, or an amber pill if close to expiring; "Rol habitual" "Conductor".
- A "Vehículos asignados" card: a table-like list, each row: vehicle name+plate "Toyota Corolla · ABC-123", role "Conductor principal", since date "Desde 10 ene 2026", a "Quitar" text link.
- A "Cuota fija" card: "Te paga $90.000 diario, lunes a sábado"; a small saldo line "Te debe $180.000 (2 días)" in green; a "Ver historial →" link.
- A documents card: small thumbnail of an uploaded cédula/licencia photo, caption "Cédula subida el 10 ene 2026", a link "Ver historial de documentos →".

Inter font, rounded cards, brand blue accents, avatars with soft brand-tinted backgrounds. Never show this person as an app user/login — they have no account.
```
