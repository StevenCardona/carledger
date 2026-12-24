// Checks FE-04 and FE-05 (vehicle page and its Documentos) end to end: every call the page makes, through the Next.js proxy as the browser does.
// Usage (API on 5346 and `npm run dev` on 3001, model available): API_URL=http://localhost:3001 node backend/scripts/check-vehicle-detail.mjs
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, check, download, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name, type = "image/jpeg") => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type });
// A 1×1 PNG: enough for the photo endpoints.
const tinyPng = Buffer.from("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==", "base64");
const photo = (name) => ({ bytes: tinyPng, name, type: "image/png" });
const send = (token, method, path, body) => api(path, { token, method, body });

const mainEmail = `carledger-detail-main-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

const readCard = async () => {
  const reading = await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") });
  return reading.body;
};
const firstReading = await readCard();
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: firstReading.readingId,
  ...(firstReading.fields ?? {}),
  type: firstReading.typeOptions?.[0]?.code,
  registrationMunicipalityId: firstReading.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 30000,
  isInMyName: false,
});
check("setup: vehicle created at 30.000 km", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;

// --- what the page loads ---
const detail = await send(main.jwt, "GET", base);
const detailFields = ["makeName", "lineName", "year", "plate", "municipalityName", "service", "modality", "currentKm", "isInUserName", "photoIds", "fuel", "purchasePrice", "estimatedValue", "assignedPeople"];
check("detail: every field the fact sheet reads", detail.status === 200 && detailFields.every((field) => field in detail.body), detailFields.filter((field) => !(field in detail.body)).join(", "));
const summary = await send(main.jwt, "GET", `${base}/summary`);
check("month card and rail: summary with result, previous, km per unit, costs and pending items",
  summary.status === 200 && ["result", "previous", "kmPerUnit", "costPerKm", "ownershipMonthlyCost", "usageMonthlyCost", "byCategory", "upcoming"].every((field) => field in summary.body),
  `status ${summary.status}`);
const trend = await send(main.jwt, "GET", `/api/dashboard/trend?months=6&vehicleId=${vehicleId}`);
check("chart: six months, oldest first", trend.status === 200 && trend.body.length === 6, `status ${trend.status} months ${trend.body.length}`);

main = await getTestToken(mainEmail);
await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 120000, quantity: 10, unit: "Gallon", isFullTank: true, km: 30200, station: "Estación de prueba" });
await send(main.jwt, "POST", `${base}/incomes`, { type: "Takings", amount: 500000 });
const history = await send(main.jwt, "GET", `${base}/history?type=All&page=1&pageSize=20`);
check("Historial: movements with their month totals", history.status === 200 && history.body.items.length >= 2 && history.body.months.length >= 1, `items ${history.body.items?.length}`);
const fuelOnly = await send(main.jwt, "GET", `${base}/history?type=Fuel&page=1&pageSize=20`);
check("Historial filter: only fuel", fuelOnly.status === 200 && fuelOnly.body.items.every((item) => item.kind === "FuelLog"), `items ${fuelOnly.body.items?.length}`);

// --- Editar datos ---
const patched = await send(main.jwt, "PATCH", base, { purchaseDate: "2023-06-15", purchasePrice: 60000000, taxAppraisal: 45000000 });
check("edit: purchase and appraisal saved, value tooltip computed", patched.status === 200 && patched.body.taxAppraisal === 45000000 && patched.body.estimatedValue > 0, `status ${patched.status}`);
const modalityChange = await send(main.jwt, "POST", `${base}/modality`, { modality: detail.body.modality, modalityDetails: null, validFrom: null });
check("edit: modality period saved", modalityChange.status === 200, `status ${modalityChange.status} ${modalityChange.body.code ?? ""}`);

// --- Actualizar kilometraje (AC2) ---
const lower = await send(main.jwt, "POST", `${base}/odometer`, { km: 1000, isCorrection: false, reason: null });
check("km lower than the last one → odometer.regression with a message to show", lower.status === 409 || lower.status === 400 ? lower.body.code === "odometer.regression" && typeof lower.body.detail === "string" : false, `${lower.status} ${lower.body.code}: ${lower.body.detail}`);
const correction = await send(main.jwt, "POST", `${base}/odometer`, { km: 1000, isCorrection: true, reason: "Le cambiaron el tablero" });
check("correction with a reason → saved and flagged", correction.status === 201 && correction.body.isCorrection === true, `status ${correction.status}`);
const afterKm = await send(main.jwt, "GET", base);
check("fact sheet km is the last reading", afterKm.body.currentKm === 1000, `km ${afterKm.body.currentKm}`);

// --- Fotos ---
main = await getTestToken(mainEmail);
const firstPhoto = await upload(`${base}/photos`, main.jwt, { file: photo("one.png") });
const secondPhoto = await upload(`${base}/photos`, main.jwt, { file: photo("two.png") });
check("photos: two uploaded, the first is the cover", firstPhoto.status === 201 && firstPhoto.body.isCover === true && secondPhoto.status === 201, `${firstPhoto.status} ${secondPhoto.status}`);
const cover = await fetch(`${process.env.API_URL}${base}/photos/${secondPhoto.body.photoId}/cover`, { method: "PUT", headers: { Authorization: `Bearer ${main.jwt}` } });
const removed = await fetch(`${process.env.API_URL}${base}/photos/${firstPhoto.body.photoId}`, { method: "DELETE", headers: { Authorization: `Bearer ${main.jwt}` } });
const afterPhotos = await send(main.jwt, "GET", base);
check("photos: cover changed and one removed", cover.status === 204 && removed.status === 204 && afterPhotos.body.photoIds.length === 1 && afterPhotos.body.coverPhotoId === secondPhoto.body.photoId, `${cover.status} ${removed.status}`);
const photoBytes = await download(`${base}/photos/${secondPhoto.body.photoId}`, main.jwt);
check("photo picture loads with the token", photoBytes.status === 200 && photoBytes.bytes.length > 0, `status ${photoBytes.status}`);

// --- Tarjeta y su historia ---
const secondReading = await readCard();
main = await getTestToken(mainEmail);
const newCard = await send(main.jwt, "POST", `${base}/card`, {
  cardReadingId: secondReading.readingId,
  ...(secondReading.fields ?? {}),
  type: afterPhotos.body.type,
  modality: afterPhotos.body.modality,
  modalityDetails: afterPhotos.body.modalityDetails,
  registrationMunicipalityId: secondReading.suggestedMunicipalityId ?? undefined,
  isInMyName: false,
});
check("new card: saved, km and purchase kept", newCard.status === 200 && newCard.body.currentKm === 1000 && newCard.body.purchasePrice === 60000000, `status ${newCard.status} ${newCard.body.code ?? ""}`);
const documents = await send(main.jwt, "GET", `${base}/documents`);
check("card history: the new card is current, the first one stays", documents.status === 200 && documents.body.length === 2 && documents.body[0].isCurrent && !documents.body[1].isCurrent, `cards ${documents.body.length}`);
const front = await download(`${base}/documents/${documents.body[1].documentId}/front`, main.jwt);
check("card picture of the previous card loads", front.status === 200 && front.bytes.length > 0, `status ${front.status}`);

// --- Documentos (FE-05) ---
main = await getTestToken(mainEmail);
const obligations = await send(main.jwt, "GET", `${base}/obligations`);
const obligationFields = ["type", "status", "nextDueDate", "lastPaidAmount", "estimatedAnnualAmount", "periodMonths", "isPayable", "source", "help"];
check("Documentos: every card field, SOAT among them",
  obligations.status === 200 && obligations.body.some((obligation) => obligation.type === "Soat") && obligations.body.every((obligation) => obligationFields.every((field) => field in obligation)),
  obligations.body.map?.((obligation) => obligation.type).join(", "));
const legalBefore = (await send(main.jwt, "GET", base)).body.monthlyLegalCost;
const today = new Date(Date.now() - 5 * 3600 * 1000).toISOString().slice(0, 10);
const soatPayment = await send(main.jwt, "POST", `${base}/obligations/Soat/payment`, { amount: 620000, paidOn: today });
check("Registrar pago SOAT: up to date with its next due date", soatPayment.status === 201 && soatPayment.body.status === "UpToDate" && soatPayment.body.nextDueDate > today && soatPayment.body.lastPaidAmount === 620000, `status ${soatPayment.status} ${soatPayment.body.code ?? ""}`);
const legalAfter = (await send(main.jwt, "GET", base)).body.monthlyLegalCost;
check("monthly legal cost reflects the payment", legalAfter !== null && legalAfter !== legalBefore, `${legalBefore} → ${legalAfter}`);
const paidHistory = await send(main.jwt, "GET", `${base}/history?type=Documents&page=1&pageSize=20`);
check("the payment shows in Historial under Documentos", paidHistory.status === 200 && paidHistory.body.items.some((item) => item.expense?.isFromDocument), `items ${paidHistory.body.items?.length}`);
const restriction = await send(main.jwt, "GET", `${base}/restrictions/today`);
check("pico y placa: no rule in force → the badge stays hidden", restriction.status === 200 && restriction.body.hasRule === false, JSON.stringify(restriction.body));

// --- another user ---
const other = await getTestToken(`carledger-detail-other-${runId}@example.com`);
await send(other.jwt, "GET", "/api/profile");
const foreign = await send(other.jwt, "GET", base);
check("another user's vehicle → 404 (the page shows \"No encontramos este vehículo\")", foreign.status === 404, `status ${foreign.status}`);

finish();
