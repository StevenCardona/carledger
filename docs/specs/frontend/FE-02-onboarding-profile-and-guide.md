# FE-02 — Onboarding, profile & first-time guide

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/fe-02-onboarding-profile-and-guide` |
| Depends on | FE-01 |

## Goal

A new user signs up, says their name and city, accepts the data policy, gets a short friendly guide of what the app does and is taken to add their first vehicle; in their profile they can upload their cédula.

## Scope

**In:**

- `/onboarding`: name, city (searchable select), consent with the text in `messages/es.json`; guard sends incomplete profiles here.
- First-time guide: 3–4 steps, skippable, repeatable from Ayuda, ending in "Agrega tu primer vehículo".
- `/profile`: name, city, cédula (front + back, camera on mobile) with reading result, confirm, and history; sign out.
- Copy with the KB §14 tone.

## Tasks

- [ ] 1. Onboarding page + guard
- [ ] 2. Guide
- [ ] 3. Profile + cédula upload component (reused by FE-03 and FE-06)
- [ ] 4. Tests for form logic

## Acceptance criteria

- [ ] AC1 — New Clerk user → onboarding → guide → vehicles page, in the browser against the API
- [ ] AC2 — Uploading a cédula from a phone camera shows name and number read; confirming saves it
- [ ] AC3 — Checked at 360 px and desktop; FE-00 states respected

## Follow-ups

## Close-out
