# Project overview — CarLedger

**CarLedger** es la hoja de vida y la contabilidad de los vehículos que una persona tiene o administra.

Fuentes: [`carledger-diseno-final.md`](../carledger-diseno-final.md) · [`dds.md`](../dds.md) · [`progress-tracker.md`](progress-tracker.md).

**Fases de producto:** 1 (esta entrega completa) · 2 · 3 · 4.

## Flujo objetivo Fase 1

1. Clerk + onboarding (C1 + C2 opcional).
2. Alta vehículo en una pantalla (5–6 campos).
3. Tanqueo / gasto / ingreso (máx. 3 obligatorios).
4. Pendientes y completar (crea gasto + siguiente).
5. Inicio: KPIs según uso; Lo que viene; últimos movimientos.
6. Detalle: Resumen | Historial | Pendientes | Ficha.
7. Tras roles/proveedores/combustible estructurado: móvil.
8. Ampliación: flotas, pólizas, planes, etc.

## En / fuera de Fase 1

**En:** núcleo simplificado, cierre plataforma (referencia, Redis, webhook), acceso (roles, proveedores), móvil, ampliación dominio listada en build-plan.

**Fuera:** cobro (Fase 4), MFA/hoja pública/comparador (2), verificación/OCR/directorio (3), compraventa (4).

## Éxito

Gates y métricas del diseño §16–18. Tanqueo &lt; 15 s en móvil; alta ≤ 60 s; personal sin “Utilidad” engañosa.
