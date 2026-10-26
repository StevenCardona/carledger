# Spec: Notificaciones push (mobile-ui)

> Diseño final: **F2-10**.

## Identificación

| Campo | Valor |
| --- | --- |
| Id | `mobile-ui-f2-10` |
| Fase | 2 |
| Proyecto | `mobile-ui` (+ job en `web-services`) |
| Dependencias | pending-items; Gate Fase 1 móvil |

## Objetivo

Expo Push: avisos de pendientes (due_soon, 3 días antes, día de vencimiento; km al cruzar umbral). Job diario 08:00 America/Bogota. Interruptor por usuario.

## Resultado esperado

Usuario con push activado recibe avisos; sin spam fuera de reglas.

## Alcance

Registro de push token; preferencia usuario; job backend; deep link a pendientes.

## Fuera de alcance

Marketing push.

## Tecnologías

Expo Notifications; web-services job.

## Criterios de aceptación

Diseño §11 F2-10.

## Pruebas mínimas

Token + job dry-run.
