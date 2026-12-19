# CarLedger — API reference (for the frontend)

The contract between `backend/` and `web/`. The frontend never calls an endpoint or reads a field that is not here. Each BC spec adds its endpoints when it is done; every route, field and error code here must exist in the code and nothing else.

**Status:** no endpoints yet (BC-01 adds `/health`).

---

## 1. Basics

- Base path `/api`. JSON, camelCase, enums as strings.
- Dates: business dates `YYYY-MM-DD` (America/Bogota); timestamps ISO 8601 UTC. Money: number in COP without decimals.
- Auth: `Authorization: Bearer <Clerk session token>` on every call except `/health`. Any `401` → sign in again.
- In development the Next.js dev server rewrites `/api/*` and `/health` to `http://localhost:5346` (one origin, no CORS).
- Lists are paged in the server: `?page=1&pageSize=20` → `{ items, page, pageSize, total }` unless a spec says otherwise.

## 2. Errors

ProblemDetails with an extra `code`:

```json
{ "status": 404, "detail": "No encontramos ese vehículo.", "code": "vehicle.not_found" }
```

Branch by `code`; `detail` is Spanish and ready to show. `429` carries `Retry-After`. Body over the limit → `413`.

Error-code catalog (each spec adds its own):

| Code | Status | When |
| --- | --- | --- |
| `request.rate_limited` | 429 | Too many requests; wait `Retry-After` seconds |

## 3. Endpoints

| Method | Route | Spec | Notes |
| --- | --- | --- | --- |
| GET | `/health` | BC-01 | Anonymous; database check |
