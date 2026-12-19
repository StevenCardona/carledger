# FE-00 — UX wireframes

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-00-ux-wireframes` |
| Depends on | — (can start right after BC-01) |

## Goal

Every screen of KB §16 drawn as a low-fidelity wireframe, before any frontend code. Each one shows the loading, empty, error and success states, at mobile and desktop width. The user approves them, ideally after showing them to two or three older vehicle owners.

## Scope

**In:**

- The screens of KB §16, including the mandatory registration-card flow (capture → reading → form → differences one by one → verified, or draft) with its failure cases (blurry photo, field not read, AI unavailable), the user's cédula and "¿está a tu nombre?", optional ID card or licence for drivers, fixed quotas with one-tap exceptions, the first-time guide, ⓘ help and tips (KB §16.1), and the friendly copy of KB §14.
- Navigation: mobile bottom bar and desktop sidebar.
- The copy for each screen, following the KB tone and glossary.

**Out:**

- Visual design, which is already in `docs/design/DESIGN.md`.
- Code.

## Decisions

- Wireframes live in `docs/design/wireframes/` (one file per screen, image or HTML) `[format to agree with the user]`.

## Tasks

To refine with the user before it starts.

## Acceptance criteria

- [ ] AC1 — One wireframe per KB §16 screen with its states, mobile and desktop.
- [ ] AC2 — Approved by the user, with notes from older users if they were shown.

## Follow-ups

## Close-out
