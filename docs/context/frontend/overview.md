# Frontend — Overview

The CarLedger web app (`web/`): a friendly, cheerful and simple app (KB §14 tone) where an owner adds vehicles from a photo of the registration card, records fuel, expenses, incomes and maintenance in a few taps, and sees what each vehicle costs, earns and needs next. It only talks to the CarLedger API ([`../bc/api-reference.md`](../bc/api-reference.md)). Responsive: the same app on a phone and a computer.

Domain: [`../knowledge-base/carledger.md`](../knowledge-base/carledger.md) · Design: [`../../design/DESIGN.md`](../../design/DESIGN.md) · How it is built: [`architecture.md`](architecture.md) · Specs: [`../../specs/frontend/README.md`](../../specs/frontend/README.md)

---

## Screens

KB §16 is the list. FE-00 draws every screen with its states (loading, empty, error, success, mobile) before any frontend code.

## Product principles

- **Built for older users** — big text, one column, few fields, clear words (KB §3, §14).
- **Nice to use** — warm copy, small celebrations, empty states that invite; never a rigid office form.
- **The card rules** — a vehicle is created from the photo of its registration card and only when the form matches it (KB §5.2); differences are shown kindly, one by one.
- **Teach as you go** — ⓘ help next to every confusing word across the app (hover, focus or tap), one tip at a time, a help page; no first-time guide (KB §16.1).
- **Rules live in the backend** — the frontend validates UX only (required, lengths).
- **Estimates say so** — any value not entered by the user shows "Estimado".
- **Nothing hidden behind colour** — urgency and profit always carry a word.

## Success

A new user signs up, adds a vehicle from the card photo until it is verified, sets a fixed quota, records a fuel log and a maintenance, and sees what is pending and the month's numbers — on a phone, without anyone explaining, against the real API. Target from the first design: 4 of 5 people aged 50+ do it unaided.
