// Checks FE-06 (Conductores, a person's page and "Quién lo maneja") end to end: every call those pages make, through the Next.js proxy as the browser does.
// Usage (API on 5346 and `npm run dev` on 3001, model available): API_URL=http://localhost:3001 node backend/scripts/check-people-pages.mjs
// Needs front.jpeg, back.jpeg (a registration card) and cedula.pdf in docs/documents (gitignored). Never prints values read from them.
import { readFileSync } from "node:fs";
import { api, check, download, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name, type = "image/jpeg") => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type });
const send = (token, method, path, body) => api(path, { token, method, body });
const addDays = (days) => new Date(Date.now() + days * 86400000).toLocaleDateString("en-CA", { timeZone: "America/Bogota" });

const mainEmail = `carledger-people-pages-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

// --- setup: one vehicle (the card's plate can only be active once per user) ---
const reading = (await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") })).body;
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.readingId,
  ...(reading.fields ?? {}),
  type: reading.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 30000,
  isInMyName: false,
});
check("setup: vehicle created", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;

// --- Conductores list ---
main = await getTestToken(mainEmail);
const emptyList = await send(main.jwt, "GET", "/api/people?status=Active&page=1&pageSize=50");
check("list: \"Cliente ocasional\" is there from the start", emptyList.status === 200 && emptyList.body.items[0]?.isGenericClient === true, `status ${emptyList.status}`);

const carlos = await send(main.jwt, "POST", "/api/people", {
  fullName: "Carlos Prueba",
  role: "Driver",
  phone: "3001234567",
  documentType: null,
  documentNumber: null,
  licenceNumber: null,
  licenceCategories: [{ category: "B1", expiryDate: addDays(10) }],
  note: null,
});
const jorge = await send(main.jwt, "POST", "/api/people", { fullName: "Jorge Prueba", role: "Driver", licenceCategories: [] });
check("Agregar persona: name, role, phone and a licence category saved", carlos.status === 201 && jorge.status === 201 && carlos.body.licenceCategories.length === 1, `status ${carlos.status} ${jorge.status}`);

const list = await send(main.jwt, "GET", "/api/people?status=Active&page=1&pageSize=50");
const listFields = ["id", "fullName", "role", "status", "isGenericClient", "currentVehicles", "licenceStatus", "nextLicenceExpiry", "currentQuota", "quotaBalance"];
const carlosRow = list.body.items?.find((person) => person.id === carlos.body.id);
check("list: every field a row reads", list.status === 200 && carlosRow !== undefined && listFields.every((field) => field in carlosRow), listFields.filter((field) => !(field in (carlosRow ?? {}))).join(", "));
check("list: a licence due in 10 days is \"Por vencer\" (badge \"Licencia vence en 10 días\")", carlosRow?.licenceStatus === "DueSoon" && carlosRow?.nextLicenceExpiry === addDays(10), `${carlosRow?.licenceStatus}`);

// --- Quién lo maneja (AC1): assign, end, assign another ---
const assigned = await send(main.jwt, "POST", `/api/vehicles/${vehicleId}/assignments`, { personId: carlos.body.id, role: "MainDriver", validFrom: addDays(-30) });
check("Asignar: Carlos as main driver, with the warnings list", assigned.status === 201 && Array.isArray(assigned.body.warnings), `status ${assigned.status} ${assigned.body.code ?? ""}`);
let assignments = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}/assignments`);
check("card: Carlos is current", assignments.status === 200 && assignments.body.current.some((assignment) => assignment.personId === carlos.body.id), `current ${assignments.body.current?.length}`);
const vehicle = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}`);
check("vehicle detail: assignedPeople shows Carlos", vehicle.body.assignedPeople?.some((person) => person.personId === carlos.body.id), "");

const ended = await send(main.jwt, "POST", `/api/assignments/${assigned.body.id}/end`, {});
const jorgeAssigned = await send(main.jwt, "POST", `/api/vehicles/${vehicleId}/assignments`, { personId: jorge.body.id, role: "MainDriver" });
assignments = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}/assignments`);
check("Quitar + Asignar: Jorge is current and Carlos goes to \"Antes\"",
  ended.status === 200 && ended.body.validTo !== null && jorgeAssigned.status === 201
    && assignments.body.current.length === 1 && assignments.body.current[0].personId === jorge.body.id
    && assignments.body.history.some((assignment) => assignment.personId === carlos.body.id && assignment.validTo !== null),
  `ended ${ended.status} assigned ${jorgeAssigned.status}`);

const carlosDetail = await send(main.jwt, "GET", `/api/people/${carlos.body.id}`);
const detailFields = ["fullName", "documentType", "documentNumber", "phone", "role", "licenceCategories", "licenceStatus", "note", "status", "isGenericClient", "assignments", "documents"];
check("person page: every field it reads", carlosDetail.status === 200 && detailFields.every((field) => field in carlosDetail.body), detailFields.filter((field) => !(field in carlosDetail.body)).join(", "));
check("person page: the vehicle shows under \"Antes\" with its dates", carlosDetail.body.assignments?.some((assignment) => assignment.vehicleId === vehicleId && assignment.validTo !== null && assignment.plate), "");

// --- Editar datos ---
const edited = await send(main.jwt, "PUT", `/api/people/${carlos.body.id}`, { ...carlos.body, phone: "3109876543", note: "Turno de día" });
check("Editar datos: phone and note replaced", edited.status === 200 && edited.body.phone === "3109876543" && edited.body.note === "Turno de día", `status ${edited.status} ${edited.body.code ?? ""}`);

// --- Subir cédula: read, applied, differences shown, photo viewable ---
main = await getTestToken(mainEmail);
const cedula = picture("cedula.pdf", "application/pdf");
const form = new FormData();
form.append("type", "IdentityCard");
form.append("front", new Blob([cedula.bytes], { type: cedula.type }), cedula.name);
const uploadResponse = await fetch(`${process.env.API_URL ?? "http://localhost:5346"}/api/people/${carlos.body.id}/document`, { method: "POST", headers: { Authorization: `Bearer ${main.jwt}` }, body: form });
const uploaded = { status: uploadResponse.status, body: await uploadResponse.json().catch(() => ({})) };
const differenceFields = (uploaded.body.differences ?? []).map((difference) => difference.field);
check("Subir cédula: saved as current, the typed name kept and its difference listed", uploaded.status === 201 && uploaded.body.document?.isCurrent === true && differenceFields.includes("fullName") && uploaded.body.person?.fullName === "Carlos Prueba", `status ${uploaded.status} ${uploaded.body.code ?? ""}`);
const front = await download(`/api/people/${carlos.body.id}/documents/${uploaded.body.document?.documentId}/front`, main.jwt);
check("Ver foto: the cédula front downloads", front.status === 200 && front.bytes.length > 1000, `status ${front.status}`);

// --- Inhabilitar / Habilitar ---
const inactivated = await send(main.jwt, "POST", `/api/people/${jorge.body.id}/inactivate`);
assignments = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}/assignments`);
const inactiveList = await send(main.jwt, "GET", "/api/people?status=Inactive&page=1&pageSize=50");
check("Inhabilitar: Jorge leaves the vehicle and shows under \"Inactivos\"",
  inactivated.status === 200 && assignments.body.current.length === 0 && inactiveList.body.items.some((person) => person.id === jorge.body.id),
  `status ${inactivated.status} current ${assignments.body.current?.length}`);
const activated = await send(main.jwt, "POST", `/api/people/${jorge.body.id}/activate`);
check("Habilitar de nuevo: Jorge is active", activated.status === 200 && activated.body.status === "Active", `status ${activated.status}`);

// --- Cliente ocasional is locked; someone else's person is not found ---
const genericId = emptyList.body.items[0].id;
const genericEdit = await send(main.jwt, "PUT", `/api/people/${genericId}`, { fullName: "Otro nombre", role: "Driver", licenceCategories: [] });
check("Cliente ocasional cannot be edited (person.generic_locked)", genericEdit.body.code === "person.generic_locked", `status ${genericEdit.status} ${genericEdit.body.code ?? ""}`);
const other = await getTestToken(`carledger-people-pages-other-${runId}@example.com`);
await send(other.jwt, "GET", "/api/profile");
const foreign = await send(other.jwt, "GET", `/api/people/${carlos.body.id}`);
check("another user's person → 404 (the page shows \"No encontramos a esta persona\")", foreign.status === 404, `status ${foreign.status}`);

finish();
