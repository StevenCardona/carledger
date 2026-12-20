# FE-00 — UX wireframes

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/fe-00-ux-wireframes` |
| Depends on | — (can start right after BC-01) |

## Goal

Every screen of KB §16 drawn before any frontend code, at mobile and desktop width, with the friendly copy of KB §14, so that views, KB and specs say the same thing. The user approves them, ideally after showing them to two or three older vehicle owners.

## Scope

**In:**

- The screens of KB §16, including the mandatory registration-card flow (capture → reading → form → differences one by one → verified, or draft), the user's cédula and "¿está a tu nombre?", optional ID card or licence for drivers, fixed quotas with one-tap exceptions, ⓘ help across the app and one tip at a time (KB §16.1).
- The dialogs the specs need: fuel, expense, income, maintenance, quota exception, document payment, new fixed quota, update km, assign driver, sell or remove, edit vehicle data, vehicle photos, add person, delete account, data policy.
- Navigation: mobile bottom bar and desktop sidebar.
- The copy for each screen, following the KB tone and glossary.

**Out:**

- Visual design, which is already in `docs/design/DESIGN.md` and `docs/design/design-system/`.
- Loading, empty and error states of each screen: designed inside the FE spec that builds the screen (the user's decision, 2026-12-19).
- Code.

## Decisions

- Wireframes are static HTML + CSS without JavaScript in `docs/design/wireframes/` (index: `index.html`), built only from `docs/design/shared/` (the same components as `design-system/index.html`); responsive, so one file covers mobile and desktop.
- Decided while reviewing them with the user (2026-12-19): D-28 (no user city), D-29 (Documentos), D-30 (no first-time guide; ⓘ everywhere), D-31 (alert lead days), D-32 (Pendientes, default filter), D-33 (vehicle photos), D-34 (what can be edited), D-35 (focused read endpoints).

## Tasks

- [x] 1. One HTML file per KB §16 screen, plus the add-vehicle steps and the dialogs
- [x] 2. Review with the user and align KB, specs and wireframes (sidebar, help tips, Pendientes, profile, help page, vehicle edit and photos, documents)
- [ ] 3. User approval

## Acceptance criteria

- [x] AC1 — One wireframe per KB §16 screen, mobile and desktop (responsive HTML; index lists 16 screens and 6 modals, plus 11 dialogs)
- [ ] AC2 — Approved by the user, with notes from older users if they were shown

## Follow-ups

- `docs/design/prompts/` were written before the wireframes and still describe old flows (city in onboarding, guided tour, email reminders): delete them or keep them as history — the user decides.

## Close-out

Screens checked in Edge at 1440 px (Inicio, detalle del vehículo with the "⋯" menu and an ⓘ open, Pendientes, Perfil). Waiting for the user's approval (AC2).
