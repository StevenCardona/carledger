// Checks FE-08 (Mantenimiento tab: plan, record dialog, history, comparison) end to end, through the Next.js proxy as the browser does.
// Usage (API on 5346 and `npm run dev` on 3001, model available): API_URL=http://localhost:3001 node backend/scripts/check-maintenance-pages.mjs
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, apiUrl, check, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type: "image/jpeg" });
const send = (token, method, path, body) => api(path, { token, method, body });
const tinyPng = Buffer.from("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==", "base64");

const mainEmail = `carledger-maintenance-pages-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

const reading = (await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") })).body;
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.readingId,
  ...(reading.fields ?? {}),
  type: reading.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 40000,
  isInMyName: false,
});
check("setup: vehicle created at 40.000 km", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const base = `/api/vehicles/${created.body.id}`;
main = await getTestToken(mainEmail);

// --- the plan the tab loads ---
const types = await send(main.jwt, "GET", "/api/catalog/maintenance-types");
check("record dialog: maintenance types as chips, \"Otro\" asks a description", types.status === 200 && types.body.some((type) => type.requiresDescription), `types ${types.body.length}`);
const plan = await send(main.jwt, "GET", `${base}/maintenance-plan`);
const itemFields = ["name", "intervalKm", "intervalMonths", "isActive", "lastSource", "remainingKm", "nextDate", "status"];
check("plan: note and items with every field a row reads", plan.status === 200 && typeof plan.body.note === "string" && plan.body.items.length > 0 && itemFields.every((field) => field in plan.body.items[0]), `items ${plan.body.items?.length}`);
const oilItem = plan.body.items.find((item) => item.code === "oil_change") ?? plan.body.items.find((item) => item.intervalKm !== null);
check("plan: with no record an item asks \"¿cuándo fue el último?\"", oilItem.lastSource === null, `lastSource ${oilItem.lastSource}`);

// --- AC1: an oil change resets the km left ---
const first = await send(main.jwt, "POST", `${base}/maintenance`, { items: [{ maintenanceTypeId: oilItem.maintenanceTypeId, otherDescription: null }], totalCost: 200000, km: 40500, date: null, workshopName: "Taller Prueba Uno", partsCost: null, laborCost: null, durationHours: 1.5, isCorrective: false, note: null });
const afterFirst = await send(main.jwt, "GET", `${base}/maintenance-plan`);
const oilAfter = afterFirst.body.items.find((item) => item.maintenanceTypeId === oilItem.maintenanceTypeId);
check("AC1: recording it resets that item: last = the record, km left = the whole interval",
  first.status === 201 && oilAfter.lastSource === "Record" && oilAfter.lastKm === 40500 && oilAfter.remainingKm === oilAfter.intervalKm,
  `status ${first.status} ${first.body.code ?? ""} left ${oilAfter?.remainingKm} interval ${oilAfter?.intervalKm}`);
const receiptForm = new FormData();
receiptForm.append("file", new Blob([tinyPng], { type: "image/png" }), "factura.png");
const receipt = await fetch(`${apiUrl}${base}/maintenance/${first.body.id}/receipt`, { method: "POST", headers: { Authorization: `Bearer ${main.jwt}` }, body: receiptForm });
check("record dialog: the receipt photo uploads after the record", receipt.status === 201, `status ${receipt.status}`);

// --- AC2: two workshops 15 % or more apart ---
const second = await send(main.jwt, "POST", `${base}/maintenance`, { items: [{ maintenanceTypeId: oilItem.maintenanceTypeId, otherDescription: null }], totalCost: 150000, km: 45600, date: null, workshopName: "taller prueba dos", partsCost: 90000, laborCost: 60000, durationHours: null, isCorrective: false, note: null });
const comparisons = await send(main.jwt, "GET", `${base}/workshop-comparisons`);
const comparison = comparisons.body[0];
check("AC2: the comparison message has both workshops and the difference",
  second.status === 201 && comparisons.status === 200 && comparison?.expensiveWorkshopName === "Taller Prueba Uno" && comparison?.difference === 50000,
  `status ${second.status} comparisons ${comparisons.body.length}`);
const workshops = await send(main.jwt, "GET", "/api/workshops?query=prueba");
check("workshop autocomplete: the account's workshops by name", workshops.status === 200 && workshops.body.length === 2, `found ${workshops.body.length}`);

// --- history and key facts ---
const history = await send(main.jwt, "GET", `${base}/history?type=Maintenance&page=1&pageSize=50`);
check("Últimos arreglos: the records with their workshop", history.status === 200 && history.body.items.length === 2 && history.body.items.every((item) => item.maintenance?.workshopName), `items ${history.body.items?.length}`);

// --- Ajustar / Agregar dato ---
const pending = afterFirst.body.items.find((item) => item.lastSource === null && item.intervalKm !== null && item.isActive);
const entered = await send(main.jwt, "PUT", `${base}/maintenance-plan/${pending.maintenanceTypeId}`, { intervalKm: pending.intervalKm, intervalMonths: pending.intervalMonths, isActive: true, lastDoneDate: "2026-01-10", lastDoneKm: 35000 });
const enteredItem = entered.body.items?.find((item) => item.maintenanceTypeId === pending.maintenanceTypeId);
check("Agregar dato: the last date and km entered count from there", entered.status === 200 && enteredItem?.lastSource === "Entered" && enteredItem?.lastKm === 35000, `status ${entered.status} ${entered.body.code ?? ""}`);
const removed = await send(main.jwt, "PUT", `${base}/maintenance-plan/${pending.maintenanceTypeId}`, { intervalKm: null, intervalMonths: null, isActive: false, lastDoneDate: null, lastDoneKm: null });
const removedItem = removed.body.items?.find((item) => item.maintenanceTypeId === pending.maintenanceTypeId);
check("Quitar del plan: the item goes out of the plan", removed.status === 200 && removedItem?.isActive === false, `status ${removed.status} ${removed.body.code ?? ""}`);

finish();
