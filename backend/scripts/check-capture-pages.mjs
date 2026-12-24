// Checks FE-07 (capture dialogs, Cuotas tab, novedades and the person's quota page) end to end, through the Next.js proxy as the browser does.
// Usage (API on 5346 and `npm run dev` on 3001, model available): API_URL=http://localhost:3001 node backend/scripts/check-capture-pages.mjs
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, check, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type: "image/jpeg" });
const send = (token, method, path, body) => api(path, { token, method, body });
const today = new Date().toLocaleDateString("en-CA", { timeZone: "America/Bogota" });

const mainEmail = `carledger-capture-pages-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

// --- setup: one vehicle and one driver ---
const reading = (await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") })).body;
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.readingId,
  ...(reading.fields ?? {}),
  type: reading.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 30000,
  isInMyName: false,
});
check("setup: vehicle created at 30.000 km", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;
main = await getTestToken(mainEmail);
const carlos = await send(main.jwt, "POST", "/api/people", { fullName: "Carlos Prueba", role: "Driver", licenceCategories: [] });

// --- Registrar tanqueo (AC1): only amount, quantity and km; the rest are defaults ---
const fuel = await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 120000, quantity: 10, unit: "Gallon", km: 30200, isFullTank: true, date: null, station: null, personId: null, acceptWarnings: false });
check("tanqueo: saved with the dialog's defaults (full tank, today)", fuel.status === 201 && fuel.body.isFullTank === true && fuel.body.date === today, `status ${fuel.status} ${fuel.body.code ?? ""}`);
const odd = { amount: 500000, quantity: 5, unit: "Gallon", km: 30400, isFullTank: false, date: null, station: null, personId: null, acceptWarnings: false };
const warned = await send(main.jwt, "POST", `${base}/fuel-logs`, odd);
const warnings = Array.isArray(warned.body.fields) ? warned.body.fields : [];
check("tanqueo: an odd price answers the warnings the dialog shows, nothing saved", warned.status === 409 && warned.body.code === "movement.needs_confirmation" && warnings.every((warning) => warning.code && warning.detail), `status ${warned.status} ${warned.body.code ?? ""}`);
const anyway = await send(main.jwt, "POST", `${base}/fuel-logs`, { ...odd, acceptWarnings: true });
check("tanqueo: \"Guardar de todos modos\" saves it", anyway.status === 201, `status ${anyway.status}`);
const lowKm = await send(main.jwt, "POST", `${base}/fuel-logs`, { ...odd, km: 100, acceptWarnings: true });
check("tanqueo: a km below the last reading is shown on the km field (odometer.regression)", lowKm.status === 400 && lowKm.body.code === "odometer.regression", `status ${lowKm.status} ${lowKm.body.code ?? ""}`);

// --- Registrar gasto: concept picker by category ---
const categories = await send(main.jwt, "GET", "/api/catalog/expense-concepts");
const concepts = categories.body.flatMap((category) => category.concepts);
const quickCodes = ["tolls", "parking", "traffic_fine", "washing"];
check("gasto: concepts by category, with the quick chips (Peajes, Parqueadero, Comparendo, Lavado)", categories.status === 200 && quickCodes.every((code) => concepts.some((concept) => concept.code === code)), `categories ${categories.body.length}`);
const tolls = concepts.find((concept) => concept.code === "tolls");
const expense = await send(main.jwt, "POST", `${base}/expenses`, { conceptId: tolls.id, amount: 15000, date: null, km: null, provider: null, description: null, personId: null, acceptWarnings: false });
check("gasto: saved with concept and amount only", expense.status === 201 && expense.body.conceptCode === "tolls", `status ${expense.status} ${expense.body.code ?? ""}`);
const other = concepts.find((concept) => concept.requiresDescription);
const noDescription = await send(main.jwt, "POST", `${base}/expenses`, { conceptId: other.id, amount: 5000, date: null, km: null, provider: null, description: null, personId: null, acceptWarnings: false });
check("gasto: \"Otro gasto\" needs what it was (the dialog asks before sending)", noDescription.body.code === "expense.description_required", `status ${noDescription.status} ${noDescription.body.code ?? ""}`);

// --- Registrar ingreso: producido, alquiler with dates, Cliente ocasional ---
const people = await send(main.jwt, "GET", "/api/people?status=Active&page=1&pageSize=50");
const genericId = people.body.items.find((person) => person.isGenericClient).id;
const takings = await send(main.jwt, "POST", `${base}/incomes`, { type: "Takings", amount: 90000, date: null, rentedFrom: null, rentedTo: null, personId: carlos.body.id, km: null, note: null });
const rental = await send(main.jwt, "POST", `${base}/incomes`, { type: "Rental", amount: 300000, date: null, rentedFrom: "2026-12-01", rentedTo: "2026-12-03", personId: genericId, km: null, note: null });
check("ingreso: producido and a rental to \"Cliente ocasional\" with its dates", takings.status === 201 && rental.status === 201 && rental.body.rentedTo === "2026-12-03", `status ${takings.status} ${rental.status} ${rental.body.code ?? ""}`);
const history = await send(main.jwt, "GET", `${base}/history?type=All&page=1&pageSize=20`);
check("Historial shows what the dialogs saved", history.body.items?.length >= 5, `items ${history.body.items?.length}`);

// --- Cuotas: suggested quota, create, "No se pagó" (AC2), abono, history ---
const catalog = await send(main.jwt, "GET", "/api/catalog/vehicle-types");
check("Cuotas: modalities carry suggestedQuota and suggestsRodamiento", catalog.body.modalities.every((modality) => "suggestedQuota" in modality && "suggestsRodamiento" in modality), "");
const quota = await send(main.jwt, "POST", `${base}/fixed-quotas`, {
  direction: "Incoming", personId: carlos.body.id, counterpartyName: null, expenseConceptId: null, amount: 90000,
  frequency: "Daily", applicableDays: "Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday", startDate: null, endDate: null, totalQuotas: null,
});
check("Nueva cuota fija: daily, every day, from today; nothing owed yet", quota.status === 201 && quota.body.balance === 0, `status ${quota.status} ${quota.body.code ?? ""}`);
const quotaId = quota.body.id;
const notPaid = await send(main.jwt, "POST", `/api/fixed-quotas/${quotaId}/entries`, { type: "NotPaid", date: today, amount: null, note: null });
const quotas = await send(main.jwt, "GET", `${base}/fixed-quotas`);
const listed = await send(main.jwt, "GET", "/api/people?status=Active&page=1&pageSize=50");
const carlosRow = listed.body.items.find((person) => person.id === carlos.body.id);
check("AC2: \"No se pagó\" today → the quota card, the people list and the badge owe $90.000 at once",
  notPaid.status === 201 && notPaid.body.balance === 90000 && quotas.body[0].balance === 90000 && carlosRow.quotaBalance === 90000 && carlosRow.currentQuota?.amount === 90000,
  `entry ${notPaid.status} ${notPaid.body.code ?? ""} card ${quotas.body[0]?.balance} list ${carlosRow?.quotaBalance}`);
const partial = await send(main.jwt, "POST", `/api/fixed-quotas/${quotaId}/entries`, { type: "DebtPayment", date: null, amount: 40000, note: null });
check("Registrar pago (abono): the balance goes down to $50.000", partial.status === 201 && partial.body.balance === 50000, `status ${partial.status} ${partial.body.code ?? ""}`);
const periods = await send(main.jwt, "GET", `/api/fixed-quotas/${quotaId}/periods?from=${today}`);
check("Ver historial: today's quota and its novedades", periods.status === 200 && periods.body.periods.some((period) => period.dueDate === today) && periods.body.events.some((event) => event.type === "NotPaid") && periods.body.events.some((event) => event.type === "DebtPayment"), `periods ${periods.body.periods?.length} events ${periods.body.events?.length}`);

// --- Person page: metrics and quota ---
const summary = await send(main.jwt, "GET", `/api/people/${carlos.body.id}/summary`);
const summaryFields = ["deliveredAmount", "quotasDue", "quotasMet", "owesAmount", "owedDates", "deliveredThisYear", "quotas"];
check("person page: the four metrics and the quota card", summary.status === 200 && summaryFields.every((field) => field in summary.body) && summary.body.owesAmount === 50000 && summary.body.quotas.length === 1, `status ${summary.status} owes ${summary.body.owesAmount}`);

// --- quota menu: amount, pause, resume, end; rodamiento ---
const amount = await send(main.jwt, "POST", `/api/fixed-quotas/${quotaId}/amount`, { amount: 100000 });
const paused = await send(main.jwt, "POST", `/api/fixed-quotas/${quotaId}/pause`, {});
const resumed = await send(main.jwt, "POST", `/api/fixed-quotas/${quotaId}/resume`, {});
check("menu: Cambiar el monto, Pausar and Reanudar", amount.body.currentAmount === 100000 && paused.body.status === "Paused" && resumed.body.status === "Active", `${amount.status} ${paused.status} ${resumed.status}`);
const ended = await send(main.jwt, "POST", `/api/fixed-quotas/${quotaId}/end`, {});
check("Terminar: the quota ends and the debt stays (today's quota took the new amount)", ended.status === 200 && ended.body.status === "Ended" && ended.body.balance === resumed.body.balance && ended.body.balance > 0, `status ${ended.status} balance ${ended.body.balance}`);
const rodamientoConcept = concepts.find((concept) => concept.code === "affiliation_fee");
const rodamiento = await send(main.jwt, "POST", `${base}/fixed-quotas`, {
  direction: "Outgoing", personId: null, counterpartyName: "Empresa afiliadora de prueba", expenseConceptId: rodamientoConcept.id, amount: 250000,
  frequency: "Monthly", applicableDays: null, startDate: null, endDate: null, totalQuotas: 12,
});
check("suggested rodamiento: an outgoing monthly quota with concept and 12 quotas", rodamiento.status === 201 && rodamiento.body.direction === "Outgoing" && rodamiento.body.totalQuotas === 12, `status ${rodamiento.status} ${rodamiento.body.code ?? ""}`);

finish();
