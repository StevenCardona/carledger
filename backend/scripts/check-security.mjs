// Checks BC-13 against the running API (Development, so Swagger is served): every route answers 401 without a token,
// the security headers, 413 over the body limit, 429 with Retry-After on the ai limit, account deletion, and that
// docs/context/bc/api-reference.md lists exactly the routes in Swagger.
// Usage: node backend/scripts/check-security.mjs   (API_URL=http://localhost:5347 for another port)
import { readFileSync } from "node:fs";
import { api, apiUrl, check, finish, getTestToken, runId } from "./lib.mjs";

const normalize = (path) => path.split("?")[0].replace(/\{[^}]+\}/g, "{}").replace(/\/$/, "");
const someId = "01a29c22-0000-7000-8000-000000000000";

// --- AC3: api-reference.md and Swagger list the same routes ---
const swagger = await (await fetch(`${apiUrl}/swagger/v1/swagger.json`)).json();
const swaggerRoutes = new Set();
for (const [path, operations] of Object.entries(swagger.paths)) {
  for (const method of Object.keys(operations)) {
    swaggerRoutes.add(`${method.toUpperCase()} ${normalize(path)}`);
  }
}
const reference = readFileSync(new URL("../../docs/context/bc/api-reference.md", import.meta.url), "utf8");
const referenceRoutes = new Set();
// A row may list sibling routes after the first one: `/api/x/{id}/front` and `/back` (the last segments change).
for (const line of reference.split(/\r?\n/)) {
  const row = line.match(/^\| (GET|POST|PUT|DELETE|PATCH) \| (.*?) \|/);
  if (!row) {
    continue;
  }

  const paths = [...row[2].matchAll(/`(\/[^`]*)`/g)].map((token) => token[1]);
  const base = normalize(paths[0] ?? "");
  referenceRoutes.add(`${row[1]} ${base}`);
  for (const sibling of paths.slice(1)) {
    const siblingSegments = normalize(sibling).split("/").filter(Boolean);
    const baseSegments = base.split("/").filter(Boolean);
    referenceRoutes.add(`${row[1]} /${[...baseSegments.slice(0, baseSegments.length - siblingSegments.length), ...siblingSegments].join("/")}`);
  }
}
for (const match of reference.matchAll(/`(GET|POST|PUT|DELETE|PATCH) (\/api\/[^`\s]+)`/g)) {
  referenceRoutes.add(`${match[1]} ${normalize(match[2])}`);
}
const missingInReference = [...swaggerRoutes].filter((route) => !referenceRoutes.has(route));
// /health is a health check, not a controller route, so Swagger does not list it.
const missingInSwagger = [...referenceRoutes].filter((route) => !swaggerRoutes.has(route) && route !== "GET /health");
check(`AC3 every Swagger route is in api-reference.md (${swaggerRoutes.size} routes)`, missingInReference.length === 0, missingInReference.join(", "));
check("AC3 every api-reference.md route exists", missingInSwagger.length === 0, missingInSwagger.join(", "));

// --- 401 without a token on every route ---
const notRejected = [];
for (const route of swaggerRoutes) {
  const [method, path] = route.split(" ");
  const response = await fetch(apiUrl + path.replaceAll("{}", someId), { method, headers: { "Content-Type": "application/json" }, body: method === "GET" ? undefined : "{}" });
  if (response.status !== 401) {
    notRejected.push(`${route} → ${response.status}`);
  }
}
check("every route answers 401 without a token", notRejected.length === 0, notRejected.join(", "));
const health = await fetch(`${apiUrl}/health`);
check("only /health is open", health.status === 200, `${health.status}`);

// --- headers ---
const headers = (await fetch(`${apiUrl}/api/profile`)).headers;
check("security headers: nosniff, DENY, no-referrer, CSP, no Server",
  headers.get("x-content-type-options") === "nosniff" && headers.get("x-frame-options") === "DENY" && headers.get("referrer-policy") === "no-referrer"
    && (headers.get("content-security-policy") ?? "").includes("default-src 'none'") && !headers.has("server"),
  [...headers.keys()].join(","));

// --- 413 and 429 ---
let main = await getTestToken(`carledger-security-main-${runId}@example.com`);
await api("/api/profile", { token: main.jwt });
const big = await fetch(`${apiUrl}/api/people`, {
  method: "POST",
  headers: { Authorization: `Bearer ${main.jwt}`, "Content-Type": "application/json" },
  body: JSON.stringify({ fullName: "x".repeat(2_000_000) }),
});
check("a JSON body over 1 MB → 413", big.status === 413, `${big.status}`);
const notAPicture = { bytes: Buffer.from("not a picture"), name: "a.txt", type: "text/plain" };
let limited = null;
for (let attempt = 0; attempt < 12 && !limited; attempt++) {
  const form = new FormData();
  form.append("front", new Blob([notAPicture.bytes], { type: notAPicture.type }), notAPicture.name);
  const response = await fetch(`${apiUrl}/api/vehicles/card-readings`, { method: "POST", headers: { Authorization: `Bearer ${main.jwt}` }, body: form });
  if (response.status === 429) {
    limited = { status: 429, retryAfter: Number(response.headers.get("retry-after")), body: await response.json() };
  }
}
check("the ai limit (10 a minute) → 429 request.rate_limited with Retry-After",
  limited?.body?.code === "request.rate_limited" && limited.retryAfter > 0,
  `${limited?.status} ${limited?.body?.code}`);

// --- account deletion ---
main = await getTestToken(`carledger-security-main-${runId}@example.com`);
const person = await api("/api/people", { token: main.jwt, method: "POST", body: { fullName: "Persona de prueba", role: "Driver", licenceCategories: [] } });
const deleted = await api("/api/profile", { token: main.jwt, method: "DELETE" });
const afterwards = await api("/api/people", { token: main.jwt });
const names = (afterwards.body.items ?? afterwards.body ?? []).map((item) => item.fullName);
check("AC2 DELETE /api/profile → 204 and signing in again starts an empty account",
  person.status === 201 && deleted.status === 204 && afterwards.status === 200 && !names.includes("Persona de prueba"),
  `${person.status} / ${deleted.status} / ${afterwards.status} ${names.join(",")}`);

finish();
