// Helpers shared by the check scripts: .env reading, a tiny test runner, the Clerk Backend API and the CarLedger API.
import { readFileSync } from "node:fs";
import { generateKeyPairSync, createSign } from "node:crypto";

export const apiUrl = process.env.API_URL ?? "http://localhost:5346";
export const env = Object.fromEntries(
  readFileSync(new URL("../../.env", import.meta.url), "utf8")
    .split(/\r?\n/)
    .filter((line) => line && !line.startsWith("#") && line.includes("="))
    .map((line) => [line.slice(0, line.indexOf("=")), line.slice(line.indexOf("=") + 1)]),
);
export const secretKey = env.Clerk__SecretKey;
export const authority = env.Clerk__Authority;
export const runId = Date.now();

let failures = 0;
export function check(name, passed, detail = "") {
  console.log(`${passed ? "PASS" : "FAIL"}  ${name}${detail ? " — " + detail : ""}`);
  if (!passed) failures++;
}

export function finish() {
  console.log(failures === 0 ? "\nAll checks passed." : `\n${failures} check(s) failed.`);
  process.exit(failures === 0 ? 0 : 1);
}

export async function clerk(path, options = {}) {
  const response = await fetch(`https://api.clerk.com/v1${path}`, {
    ...options,
    headers: { Authorization: `Bearer ${secretKey}`, "Content-Type": "application/json" },
  });
  return { status: response.status, body: await response.json().catch(() => ({})) };
}

export async function getTestToken(email) {
  const found = await clerk(`/users?email_address=${encodeURIComponent(email)}`);
  let user = Array.isArray(found.body) ? found.body[0] : undefined;
  if (!user) {
    const created = await clerk("/users", {
      method: "POST",
      body: JSON.stringify({ email_address: [email], skip_password_requirement: true }),
    });
    user = created.body;
  }
  const session = await clerk("/sessions", { method: "POST", body: JSON.stringify({ user_id: user.id }) });
  const token = await clerk(`/sessions/${session.body.id}/tokens`, { method: "POST", body: "{}" });
  return { jwt: token.body.jwt, clerkUserId: user.id };
}

export function forgeToken(subject) {
  const { privateKey } = generateKeyPairSync("rsa", { modulusLength: 2048 });
  const encode = (value) => Buffer.from(JSON.stringify(value)).toString("base64url");
  const header = encode({ alg: "RS256", typ: "JWT", kid: "other-instance" });
  const now = Math.floor(Date.now() / 1000);
  const payload = encode({ sub: subject, iss: authority, iat: now, exp: now + 300 });
  const signature = createSign("RSA-SHA256").update(`${header}.${payload}`).sign(privateKey).toString("base64url");
  return `${header}.${payload}.${signature}`;
}

export async function upload(path, token, files) {
  const form = new FormData();
  for (const [field, { bytes, name, type }] of Object.entries(files)) {
    form.append(field, new Blob([bytes], { type }), name);
  }
  const response = await fetch(`${apiUrl}${path}`, { method: "POST", headers: { Authorization: `Bearer ${token}` }, body: form });
  return { status: response.status, body: await response.json().catch(() => ({})) };
}

export async function download(path, token) {
  const response = await fetch(`${apiUrl}${path}`, { headers: { Authorization: `Bearer ${token}` } });
  return { status: response.status, bytes: Buffer.from(await response.arrayBuffer()) };
}

export async function api(path, { token, method = "GET", body } = {}) {
  const response = await fetch(`${apiUrl}${path}`, {
    method,
    headers: { ...(token ? { Authorization: `Bearer ${token}` } : {}), ...(body ? { "Content-Type": "application/json" } : {}) },
    body: body ? JSON.stringify(body) : undefined,
  });
  return { status: response.status, body: await response.json().catch(() => ({})) };
}

