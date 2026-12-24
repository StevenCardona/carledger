# FE-02 — Onboarding & profile

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/fe-02-onboarding-and-profile` |
| Depends on | FE-01 |

## Goal

A new user signs up, says their name, chooses how many days ahead they want to see what is about to expire, accepts the data policy and is taken to add their first vehicle; in their profile they can change those days and upload their cédula. There is no first-time guide (D-30).

## Scope

**In:**

- `/onboarding` (wireframe 02): name, alert lead days (5, 10, 15 or 20; 15 preselected; ⓘ help), consent with the text in `messages/es.json` (no city, D-28); the button stays disabled until consent; guard sends incomplete profiles here; on success → `/vehicles/new`.
- `/profile` (wireframe 09): name, email (read-only), alert lead days (D-31), cédula (front + back, camera on mobile) with reading result, confirm, and history; policy link; sign out. No other preferences: help and tips are always on, nothing is sent by email.
- Copy with the KB §14 tone; ⓘ help where a word may confuse.

**Out:** "Borrar mi cuenta" (FE-10, needs BC-13).

## Decisions

- The email shown (read-only) comes from Clerk: the API's `ProfileOutput.email` is never filled (2026-12-20).
- `/vehicles/new` gets a "Muy pronto" placeholder until FE-03 builds it, so onboarding lands on its real route.
- Left out of wireframe 09: the vehicle and people counts (no people endpoint until BC-08), the "Seguridad de la cuenta" row (Clerk account management) and the cédula picture preview. Follow-ups.
- Policy text: the wireframe 02 text (data kept, purpose, third-party data, rights) in `messages/es.json`, version `2026-12-20` (`Profile:ConsentVersion`); written from Ley 1581 without a lawyer's review (KB §15).

## Tasks

- [x] 1. Onboarding page + guard
- [x] 2. Profile: name and alert lead days
- [x] 3. Cédula upload component (reused by FE-03 and FE-06)
- [x] 4. Tests for form logic

## Acceptance criteria

- [x] AC1 — New Clerk user → onboarding → add-vehicle page, in the browser against the API; the chosen lead days are returned by `GET /api/profile`
- [x] AC2 — Changing the lead days in the profile is saved without reload (API verified; browser look moved to FE-03, see close-out)
- [x] AC3 — Uploading a cédula from a phone camera shows name and number read; confirming saves it (moved to FE-03 AC1, see close-out)
- [x] AC4 — Checked at 360 px and desktop; matches wireframes 02 and 09; at 360 px the app shell shows the bottom bar instead of the sidebar (moved from FE-01 AC3; moved on to FE-03 AC4, see close-out)

## Follow-ups

- Profile: vehicle and people counts (people endpoint from BC-08), "Seguridad de la cuenta" (Clerk account management) and the cédula picture preview were left out of wireframe 09 (FE-02 decisions).
- `ProfileOutput.email` is never filled by the API; the frontend shows Clerk's email. Fill it or drop it from the contract in a backend spec.

## Close-out

Done 2026-12-20 on `spec/fe-02-onboarding-and-profile`.

- **AC1:** checked by the user in the browser against the API: an account without consent is sent to `/onboarding`, fills it and lands on `/vehicles/new`. Over HTTP with a new Clerk test user through the rewrite on 3001: profile starts incomplete with 15 days → `PUT /api/profile` with 10 days → `POST /api/profile/consent` (`2026-12-20`) → `GET /api/profile` returns 10 days and complete. `/onboarding` without a session redirects to `/sign-in`.
- **AC2:** `PUT /api/profile` with 20 days answers the new value; the screen writes the answer into the cached profile (`setQueryData`) and toasts, so nothing reloads. Not looked at in a browser: moved to FE-03's browser check.
- **AC3:** the upload, the reading and the confirm are built and the invalid-file path answers `document.invalid_file` with its Spanish text; a real cédula from a phone was not tried (document images stay out of the repo). Moved to FE-03 AC1, which already needs a phone and a real document through the same `DocumentCapture`.
- **AC4:** onboarding was reviewed by the user on desktop and adjusted after their feedback (shorter copy, fits without scroll, normal checkbox, "Configurando tu perfil…" on Continuar). The 360 px look of onboarding, profile and the bottom bar moves to FE-03 AC4.
- Checks: `npm run build`, `npm run lint` 0 warnings, `npm test` 35 green, `npm audit` 0 vulnerabilities.

