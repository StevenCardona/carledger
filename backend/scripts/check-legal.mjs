// Checks BC-07 (legal documents, payment, monthly cost, restrictions, help) against the running API, the Clerk
// development instance and a real registration card.
// Usage (API running, model available): node backend/scripts/check-legal.mjs   (API_URL=http://localhost:5347 for another port)
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored, personal data).
// Never prints values read from the documents.
import { readFileSync } from "node:fs";
import { api, check, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type: "image/jpeg" });
const send = (token, method, path, body) => api(path, { token, method, body });
const bogotaToday = () => new Date(Date.now() - 5 * 3600 * 1000).toISOString().slice(0, 10);
const addMonths = (isoDate, months) => {
  const date = new Date(`${isoDate}T00:00:00Z`);
  date.setUTCMonth(date.getUTCMonth() + months);
  return date.toISOString().slice(0, 10);
};

const main = await getTestToken(`carledger-legal-main-${runId}@example.com`);
const other = await getTestToken(`carledger-legal-other-${runId}@example.com`);

// A vehicle to work with: read the card and create it.
const reading = await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") });
const fields = reading.body.fields ?? {};
const form = {
  cardReadingId: reading.body.readingId,
  ...fields,
  type: reading.body.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.body.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 45000,
  isInMyName: false,
};
const created = await send(main.jwt, "POST", "/api/vehicles", form);
check("setup: vehicle created", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const id = created.body.id;

// --- documents of the vehicle ---
const list = await send(main.jwt, "GET", `/api/vehicles/${id}/obligations`);
const types = (list.body ?? []).map((item) => item.type);
check("list: SOAT and RTM always apply", list.status === 200 && types.includes("Soat") && types.includes("TechnicalInspection"), `status ${list.status}: ${types.join(", ")}`);
const everyItemHasSource = (list.body ?? []).every((item) => item.ruleId && item.source && item.help && item.status);
check("list: every document has rule id, source, help and status", everyItemHasSource);
const soatBefore = (list.body ?? []).find((item) => item.type === "Soat");
check("list: SOAT without payment has no data and no estimate", soatBefore?.status === "NoData" && soatBefore?.estimatedAnnualAmount === null, JSON.stringify({ status: soatBefore?.status }));

// --- AC3: a SOAT payment of $447.300 ---
const paidOn = bogotaToday();
const paid = await send(main.jwt, "POST", `/api/vehicles/${id}/obligations/Soat/payment`, { amount: 447300, paidOn });
check("AC3 payment → 201, due in 12 months, up to date", paid.status === 201 && paid.body.nextDueDate === addMonths(paidOn, 12) && paid.body.status === "UpToDate", `status ${paid.status} ${paid.body.code ?? ""} next ${paid.body.nextDueDate}`);
const detail = await send(main.jwt, "GET", `/api/vehicles/${id}`);
check("AC3 legal monthly cost in the detail = 37.000", detail.status === 200 && detail.body.monthlyLegalCost === 37000, `monthlyLegalCost ${detail.body.monthlyLegalCost}`);

// --- AC6: SOAT due in 12 days: Por vencer with 15 lead days, Al día with 10 ---
const dueDate = new Date(`${paidOn}T00:00:00Z`);
dueDate.setUTCDate(dueDate.getUTCDate() + 12);
const dueIn12Days = dueDate.toISOString().slice(0, 10);
await send(main.jwt, "POST", `/api/vehicles/${id}/obligations/Soat/payment`, { amount: 447300, paidOn, validUntil: dueIn12Days });
await send(main.jwt, "PUT", "/api/profile", { fullName: "Prueba BC-07", alertLeadDays: 15 });
const with15 = (await send(main.jwt, "GET", `/api/vehicles/${id}/obligations`)).body.find((item) => item.type === "Soat");
await send(main.jwt, "PUT", "/api/profile", { fullName: "Prueba BC-07", alertLeadDays: 10 });
const with10 = (await send(main.jwt, "GET", `/api/vehicles/${id}/obligations`)).body.find((item) => item.type === "Soat");
check("AC6 due in 12 days: DueSoon with 15 lead days, UpToDate with 10", with15?.status === "DueSoon" && with10?.status === "UpToDate", `${with15?.status} / ${with10?.status}`);

// --- errors ---
const notApplicable = await send(main.jwt, "POST", `/api/vehicles/${id}/obligations/UsefulLife/payment`, { amount: 1000, paidOn });
check("payment of a document that does not apply → 404 obligation.not_applicable", notApplicable.status === 404 && notApplicable.body.code === "obligation.not_applicable", `${notApplicable.status} ${notApplicable.body.code}`);
const future = await send(main.jwt, "POST", `/api/vehicles/${id}/obligations/Soat/payment`, { amount: 1000, paidOn: "2099-01-01" });
check("payment in the future → 400 obligation.invalid_paid_on", future.status === 400 && future.body.code === "obligation.invalid_paid_on", `${future.status} ${future.body.code}`);

// --- restrictions and help ---
const restriction = await send(main.jwt, "GET", `/api/vehicles/${id}/restrictions/today`);
check("restrictions/today: no verified rule → no restriction", restriction.status === 200 && restriction.body.hasRule === false && restriction.body.isRestricted === false, JSON.stringify(restriction.body));
const help = await send(main.jwt, "GET", "/api/help/obligations");
check("help: every document with applies-to and help text", help.status === 200 && help.body.length > 0 && help.body.every((item) => item.appliesTo && item.help && item.jurisdictionName), `${help.body.length} items`);
const anonymousHelp = await api("/api/help/obligations");
check("help needs a session", anonymousHelp.status === 401, `status ${anonymousHelp.status}`);

// --- another user's vehicle → 404 ---
const foreign = [
  ["GET", `/api/vehicles/${id}/obligations`],
  ["POST", `/api/vehicles/${id}/obligations/Soat/payment`, { amount: 1000, paidOn }],
  ["GET", `/api/vehicles/${id}/restrictions/today`],
];
let allNotFound = true;
for (const [method, path, body] of foreign) {
  const answer = await send(other.jwt, method, path, body);
  if (answer.status !== 404) {
    allNotFound = false;
    console.log(`      ${method} ${path} → ${answer.status}`);
  }
}
check("another user's vehicle → 404 on every legal route", allNotFound);

finish();
