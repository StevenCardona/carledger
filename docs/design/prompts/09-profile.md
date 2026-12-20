# Perfil

Route: `/profile`. Includes the user's own cédula (used once to verify ownership of vehicles registered "a tu nombre", KB §5.2), city, consent, notification preferences, and sign-out. One account, no role/permissions section.

## Prompt — Mobile (390×844)

```
Design a mobile web screen (390x844) for "CarLedger", "Perfil". Light background #F8FAFC, Inter font, bottom tab bar visible ("Perfil" active).

Top: centered large avatar circle with initials "SC" on a brand-blue tinted background, name "Steven Cardona" bold 20px below it, caption gray "Bogotá · steven@correo.com".

Below: a card "Tu identidad" (white, rounded, soft shadow): row "Cédula" with a small thumbnail of an uploaded ID photo and a green "Verificada ✓" pill; caption "Se usa para confirmar los vehículos que están a tu nombre."; a text link "Actualizar foto".

Below: a card "Preferencias": rows with labels and trailing switches (brand-blue ON state): "Recordarme vencimientos por correo" (ON), "Consejos y ayudas en pantalla" (ON); a select row "Ciudad" showing "Bogotá" with a chevron.

Below: a card "Cuenta": rows as plain list items with chevrons: "Cambiar contraseña", "Política de privacidad", "Ayuda y preguntas frecuentes".

Bottom: a plain, lower-emphasis button "Cerrar sesión" in red/error text, no fill, centered.

Warm, simple, no "rol" or "permisos" section — this is a personal profile, not an admin account.
```

## Prompt — Desktop (1440×900)

```
Design a desktop web screen (1440x900) for "CarLedger", "Perfil", with the dark sidebar on the left (Inicio, Mis vehículos, Lo que viene, Conductores, Ayuda; footer items "Configuración" and "Cerrar sesión" highlighted since we're near there).

Content area (#F8FAFC, padding 24px), centered content max-width ~720px:
- Header: title "Perfil" bold 28px; below, a horizontal profile summary bar (white rounded card): avatar circle "SC", name "Steven Cardona" bold, caption "Bogotá · steven@correo.com", a secondary button "Editar perfil" aligned right.
- Card "Tu identidad": row with a small cédula photo thumbnail, label "Cédula" bold, a green "Verificada ✓" pill, caption "Se usa para confirmar los vehículos que están a tu nombre. Se compara con cada tarjeta que digas que es tuya."; a text link "Actualizar foto" in brand blue.
- Card "Preferencias": two toggle rows with brand-blue switches ("Recordarme vencimientos por correo" ON, "Consejos y ayudas en pantalla" ON) and a "Ciudad" select row showing "Bogotá".
- Card "Cuenta y seguridad": rows "Cambiar contraseña", "Política de privacidad (Ley 1581 de 2012)", "Ayuda y preguntas frecuentes", each with a chevron.
- Bottom: a plain red-text "Cerrar sesión" link/button, no fill, left-aligned under the last card.

Inter font, rounded 12-16px cards, soft shadows, calm and personal rather than "enterprise settings".
```
