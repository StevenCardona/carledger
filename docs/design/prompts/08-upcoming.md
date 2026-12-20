# Lo que viene

Route: `/upcoming`. Single list, computed on read, sorted by urgency: legal due dates, maintenance by date/km, driver license expirations, end of useful life, late fixed-quota payments (KB §11). Urgency always shown with text **and** color, never color alone.

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", "Lo que viene" list. Light background #F8FAFC, Inter font, bottom tab bar visible.

Top: title "Lo que viene" bold 22px, subtext gray "Todo lo que necesitas atender, de lo más urgente a lo que puede esperar."

Below: 3 filter chips: "Todo" (selected, filled brand blue), "Papeles", "Mantenimiento".

Below: a vertical list of alert rows, grouped by urgency with small section labels:
Section "Vencido" (red #EF4444 label with a small icon):
- Row: shield icon, "SOAT · Yamaha MT-03 · KTM-45F", red pill "Vencido · hace 3 días", a small primary button "Registrar pago".

Section "Por vencer" (amber #F59E0B label):
- Row: shield icon, "SOAT · Toyota Corolla · ABC-123", amber pill "Por vencer · 12 días", button "Renovar".
- Row: wrench icon, "Cambio de aceite · Toyota Corolla", amber pill "Te quedan 300 km", button "Registrar".
- Row: id-card icon, "Licencia de Jhon Pérez", amber pill "Vence en 20 días", button "Ver conductor".
- Row: wallet icon, "Cuota de Cootaxi sin pagar", amber pill "1 mes atrasado", button "Ver cuota".

Section "Al día" (green #22C55E label, collapsed/shorter):
- Row: clipboard icon, "Técnico-mecánica · Toyota Corolla", green pill "Al día".

Each row is a white rounded card with soft shadow, icon left, two-line text middle, pill + button right. Never color-only — every pill has text.
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger", "Lo que viene", with the dark sidebar on the left (Inicio, Mis vehículos, Lo que viene (active), Conductores, Ayuda).

Content area (#F8FAFC, padding 24px):
- Header: title "Lo que viene" bold 28px, subtext gray "Todo lo que necesitas atender, de lo más urgente a lo que puede esperar."; filter chips "Todo (6)", "Papeles (4)", "Mantenimiento (1)", "Conductores (1)"; a small legend top-right: red dot "Vencido", amber dot "Por vencer", green dot "Al día".
- A table-like list (white rounded card container, rows separated by thin dividers #E2E8F0), each row: left icon, vehicle/person name + plate, obligation name, a pill with urgency + days text ("Vencido · hace 3 días" red, "Por vencer · 12 días" amber, "Al día" green), a right-aligned amount if relevant ("$620.000 estimado"), and an action button ("Registrar pago", "Renovar", "Ver conductor", "Registrar").
- Rows sorted with "Vencido" items first (red left border accent), then "Por vencer" (amber accent), then "Al día" (green accent, visually lighter/collapsed).

Inter font, rounded 12-16px, brand blue for primary actions, semantic colors strictly for urgency meaning, generous row height (comfortable to scan for an older user).
```
