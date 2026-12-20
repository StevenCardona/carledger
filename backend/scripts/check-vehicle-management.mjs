// Checks BC-06 (manage vehicles, photos, new card, modality, odometer, value) against the running API, the Clerk
// development instance and a real registration card. Needs the migration AddOdometerCorrectionReason applied.
// Usage (API running on :5346, model available): node backend/scripts/check-vehicle-management.mjs
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored, personal data).
// Never prints values read from the documents.
import { readFileSync } from "node:fs";
import { api, check, clerk, download, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type: "image/jpeg" });
const cardFiles = () => ({ front: picture("front.jpeg"), back: picture("back.jpeg") });
const send = (token, method, path, body) => api(path, { token, method, body });
const sendFile = (path, token, name) => upload(path, token, { file: picture(name) });

const main = await getTestToken(`carledger-manage-main-${runId}@example.com`);
const other = await getTestToken(`carledger-manage-other-${runId}@example.com`);

// A vehicle to work with: read the card, create it not in the user's name.
const reading = await upload("/api/vehicles/card-readings", main.jwt, cardFiles());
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

// --- list and detail ---
const list = await send(main.jwt, "GET", "/api/vehicles");
check("list: one active vehicle with km 45000 and no photos", list.status === 200 && list.body.total === 1 && list.body.items[0].currentKm === 45000 && list.body.items[0].photoIds.length === 0, `status ${list.status}`);
check("list: filter by another type is empty", (await send(main.jwt, "GET", "/api/vehicles?type=Bus")).body.total === 0);
const detail = await send(main.jwt, "GET", `/api/vehicles/${id}`);
check("detail: card data, modality and no value without purchase data", detail.status === 200 && detail.body.plate === fields.plate && detail.body.modality != null && detail.body.estimatedValue === null && !JSON.stringify(detail.body).toLowerCase().includes("owner"), `status ${detail.status}`);

// --- AC1: another user's vehicle → 404 everywhere ---
const foreignCalls = [
  ["GET", `/api/vehicles/${id}`], ["PATCH", `/api/vehicles/${id}`, { purchasePrice: 1 }], ["POST", `/api/vehicles/${id}/modality`, { modality: "PersonalUse" }],
  ["GET", `/api/vehicles/${id}/documents`], ["GET", `/api/vehicles/${id}/odometer`], ["POST", `/api/vehicles/${id}/odometer`, { km: 50000 }],
  ["GET", `/api/vehicles/${id}/photos/00000000-0000-0000-0000-000000000000`],
];
let allNotFound = true;
for (const [method, path, body] of foreignCalls) {
  const answer = await send(other.jwt, method, path, body);
  if (answer.status !== 404) {
    allNotFound = false;
    console.log(`      ${method} ${path} → ${answer.status}`);
  }
}
check("AC1 another user's vehicle → 404 on every route", allNotFound);
check("AC1 another user's list is empty", (await send(other.jwt, "GET", "/api/vehicles")).body.total === 0);

// --- edit and value (AC3, AC4) ---
const threeYearsAgo = new Date();
threeYearsAgo.setFullYear(threeYearsAgo.getFullYear() - 3);
const purchaseDate = threeYearsAgo.toISOString().slice(0, 10);
const patched = await send(main.jwt, "PATCH", `/api/vehicles/${id}`, { purchaseDate, purchasePrice: 60000000, taxAppraisal: 38000000 });
check("AC3 bought at 60.000.000 three years ago → estimate 42.000.000", patched.status === 200 && patched.body.estimatedValue === 42000000 && patched.body.taxAppraisal === 38000000, `status ${patched.status} value ${patched.body.estimatedValue}`);
const locked = await send(main.jwt, "PATCH", `/api/vehicles/${id}`, { plate: "ZZZ999", year: 2018 });
check("AC4 PATCH with a plate or year → 400 vehicle.card_field_locked", locked.status === 400 && locked.body.code === "vehicle.card_field_locked", `status ${locked.status} ${locked.body.code ?? ""}`);

// --- AC5: photos ---
const first = await sendFile(`/api/vehicles/${id}/photos`, main.jwt, "front.jpeg");
check("photo: the first becomes the cover", first.status === 201 && first.body.isCover === true, `status ${first.status}`);
const second = await sendFile(`/api/vehicles/${id}/photos`, main.jwt, "back.jpeg");
check("photo: the second is not the cover", second.status === 201 && second.body.isCover === false);
const picturePath = (photoId) => `/api/vehicles/${id}/photos/${photoId}`;
const file = await download(picturePath(first.body.photoId), main.jwt);
check("photo: downloads the same bytes (decrypted)", file.status === 200 && file.bytes.equals(picture("front.jpeg").bytes));
check("photo: another user cannot download it", (await download(picturePath(first.body.photoId), other.jwt)).status === 404);
for (let count = 0; count < 3; count++) {
  await sendFile(`/api/vehicles/${id}/photos`, main.jwt, "back.jpeg");
}
const sixth = await sendFile(`/api/vehicles/${id}/photos`, main.jwt, "back.jpeg");
check("AC5 a sixth photo → 400 vehicle.photo_limit", sixth.status === 400 && sixth.body.code === "vehicle.photo_limit", `status ${sixth.status} ${sixth.body.code ?? ""}`);
const notAPicture = await upload(`/api/vehicles/${id}/photos`, main.jwt, { file: { bytes: Buffer.alloc(50, 1), name: "foto.jpg", type: "image/jpeg" } });
check("photo: a file that is not a picture → 400 vehicle.invalid_photo", notAPicture.status === 400 && notAPicture.body.code === "vehicle.invalid_photo");
const newCover = await send(main.jwt, "PUT", `${picturePath(second.body.photoId)}/cover`);
check("photo: change the cover", newCover.status === 204 && (await send(main.jwt, "GET", `/api/vehicles/${id}`)).body.coverPhotoId === second.body.photoId);
const removedCover = await send(main.jwt, "DELETE", picturePath(second.body.photoId));
const afterRemoval = await send(main.jwt, "GET", `/api/vehicles/${id}`);
check("AC5 removing the cover makes the next photo the cover", removedCover.status === 204 && afterRemoval.body.coverPhotoId != null && afterRemoval.body.coverPhotoId !== second.body.photoId && afterRemoval.body.photoIds.length === 4);

// --- AC2: odometer ---
const regression = await send(main.jwt, "POST", `/api/vehicles/${id}/odometer`, { km: 40000 });
check("AC2 lower than the last → 400 odometer.regression", regression.status === 400 && regression.body.code === "odometer.regression", `status ${regression.status} ${regression.body.code ?? ""}`);
const noReason = await send(main.jwt, "POST", `/api/vehicles/${id}/odometer`, { km: 1200, isCorrection: true });
check("a correction without a reason → 400 odometer.reason_required", noReason.status === 400 && noReason.body.code === "odometer.reason_required");
const higher = await send(main.jwt, "POST", `/api/vehicles/${id}/odometer`, { km: 46000 });
check("a higher reading → 201 Manual", higher.status === 201 && higher.body.source === "Manual", `status ${higher.status}`);
const correction = await send(main.jwt, "POST", `/api/vehicles/${id}/odometer`, { km: 1200, isCorrection: true, reason: "Cambié el tablero" });
check("AC2 a correction with a reason → saved and flagged", correction.status === 201 && correction.body.isCorrection === true && correction.body.reason === "Cambié el tablero", `status ${correction.status} ${correction.body.code ?? ""}`);
const readings = await send(main.jwt, "GET", `/api/vehicles/${id}/odometer`);
check("readings: newest first, 3 of them", readings.status === 200 && readings.body.total === 3 && readings.body.items[0].km === 1200);
check("the current km follows the correction", (await send(main.jwt, "GET", `/api/vehicles/${id}`)).body.currentKm === 1200);

// --- modality ---
const modality = await send(main.jwt, "POST", `/api/vehicles/${id}/modality`, { modality: "Taxi" });
check("a modality that does not fit → 400 vehicle.modality_not_allowed", modality.status === 400 && modality.body.code === "vehicle.modality_not_allowed", `status ${modality.status} ${modality.body.code ?? ""}`);
const allowed = (await send(main.jwt, "GET", "/api/catalog/vehicle-types")).body.modalities.find((item) => item.service === fields.service && item.types.includes(form.type) && item.code !== detail.body.modality);
if (allowed) {
  const changed = await send(main.jwt, "POST", `/api/vehicles/${id}/modality`, { modality: allowed.code });
  check("change modality → the detail shows the new one", changed.status === 200 && changed.body.modality === allowed.code, `status ${changed.status} ${changed.body.code ?? ""}`);
} else {
  console.log("SKIP  no other modality fits this vehicle");
}

// --- AC4: new card keeps the old one in history ---
const newReading = await upload("/api/vehicles/card-readings", main.jwt, cardFiles());
const cardForm = { cardReadingId: newReading.body.readingId, ...newReading.body.fields, isInMyName: false };
const mismatch = await send(main.jwt, "POST", `/api/vehicles/${id}/card`, { ...cardForm, year: fields.year - 1 });
check("new card: a changed year → 400 vehicle.card_mismatch", mismatch.status === 400 && mismatch.body.code === "vehicle.card_mismatch", `status ${mismatch.status} ${mismatch.body.code ?? ""}`);
const replaced = await send(main.jwt, "POST", `/api/vehicles/${id}/card`, cardForm);
check("new card: accepted when it matches", replaced.status === 200 && replaced.body.plate === fields.plate, `status ${replaced.status} ${replaced.body.code ?? ""}`);
const documents = await send(main.jwt, "GET", `/api/vehicles/${id}/documents`);
check("AC4 the old card stays in history, only the new one is current", documents.status === 200 && documents.body.length === 2 && documents.body.filter((card) => card.isCurrent).length === 1 && documents.body[0].isCurrent, `cards ${documents.body.length}`);
const oldCard = documents.body.find((card) => !card.isCurrent);
const oldFront = await download(`/api/vehicles/${id}/documents/${oldCard.documentId}/front`, main.jwt);
check("the old card's picture downloads, another user cannot", oldFront.status === 200 && (await download(`/api/vehicles/${id}/documents/${oldCard.documentId}/front`, other.jwt)).status === 404);

console.log(`      verify in the database: select count(*) from odometer_readings where is_correction and reason is not null and vehicle_id = '${id}'  (expect 1)`);
await clerk(`/users/${main.clerkUserId}`, { method: "DELETE" });
await clerk(`/users/${other.clerkUserId}`, { method: "DELETE" });
finish();
