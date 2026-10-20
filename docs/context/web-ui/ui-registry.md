# UI registry — web-ui

Documento vivo. Actualizar después de construir cada componente reutilizable.

Antes de crear uno nuevo: buscar aquí si ya existe algo equivalente. Las reglas visuales están en `docs/design/design-system.md`. Las reglas de estructura y nombrado están en `code-standards.md`.

Al registrar un componente, indicar si vive en una feature (`features/<feature>/...`), en `shared/layout`, `shared/guards` o en `shared/components`.

## Componentes

| Nombre | Ruta | Notas |
| --- | --- | --- |
| `Button` | `shared/components/ui/button.tsx` | Primitivo shadcn |
| `Skeleton` | `shared/components/ui/skeleton.tsx` | Esqueletos de carga |
| `Dialog` | `shared/components/ui/dialog.tsx` | Diálogo shadcn (Radix); acciones de captura en detalle |
| `Switch` | `shared/components/ui/switch.tsx` | Switch shadcn (Radix); ON usa `bg-primary` |
| `Toaster` | `shared/components/ui/sonner.tsx` | Toasts (Sonner), tema claro |
| `AuthScreen` | `features/auth/auth-screen.tsx` | Layout partido auth (marketing + Clerk); sin tabs propias |
| `AuthMarketingPanelView` | `features/auth/components/auth-marketing-panel.view.tsx` | Panel lavanda; centrado en móvil |
| `ProtectedRoute` | `shared/guards/protected-route.tsx` | Gate de sesión Clerk (cliente) |
| `ProfileGate` | `shared/guards/profile-gate.tsx` | Redirect a `/onboarding` si el perfil de dominio está incompleto |
| `OnboardingScreen` | `features/onboarding/onboarding-screen.tsx` | Formulario post-login (ciudad, teléfono, consentimiento) |
| `AppShell` | `shared/layout/app-shell.tsx` | Shell autenticado; pie con `SidebarAccount` |
| `SidebarAccount` | `shared/layout/sidebar-account.tsx` | Nombre + email; fila completa abre `UserButton` |
| `APP_ROUTES` / nav items | `shared/layout/navigation.ts` | Rutas y ítems de sidebar / barra móvil |
| `PageHeader` | `shared/components/page-header.tsx` | Título + descripción + slot de acciones |
| `FieldLabel` / `RequiredMark` | `shared/components/field-label.tsx` | Label de formulario; `required` añade `*` rojo (`text-destructive`) |
| `MoneyText` / `formatMoneyAmount` | `shared/components/money-text.tsx` | Formato COP y tonos semánticos |
| `MetricCard` | `shared/components/metric-card.tsx` | KPI (label, icono, Number, footer) |
| `FilterChips` | `shared/components/filter-chips.tsx` | Pills de filtro (primario / outline) |
| `VehicleSummaryCard` | `shared/components/vehicle-summary-card.tsx` | Tarjeta de vehículo (foto placeholder, métricas, CTA detalle) |
| `AddVehicleCard` | `shared/components/add-vehicle-card.tsx` | Tarjeta punteada de alta |
| `StatusBadge` | `shared/components/status-badge.tsx` | Pill de estado con tonos semánticos |
| `VehiclePhoto` | `shared/components/vehicle-photo.tsx` | Placeholder de foto de vehículo |
| `RemindersCard` | `shared/components/reminders-card.tsx` | Próximos vencimientos con chips de urgencia; slot opcional `rowAction` por fila |
| `TransactionRow` | `shared/components/transaction-row.tsx` | Fila de evento / historial |
| `CategoryBarChart` | `shared/components/category-bar-chart.tsx` | Barras CSS apiladas por categoría (sin lib de charts) |
| `VehicleList` | `features/vehicles/vehicle-list/vehicle-list.tsx` | Lista / main de vehículos (smart + view) |
| `VehicleDetail` | `features/vehicles/vehicle-detail/vehicle-detail.tsx` | Detalle de vehículo (smart + view); cabecera cableada a API |
| `VehicleForm` | `features/vehicles/vehicle-form/vehicle-form.tsx` | Wizard alta/edición (Tipo → Ficha → Actividad → Legal); catálogo + POST/PUT |
| `ExpenseForm` | `features/vehicles/expense-form/expense-form.tsx` | Alta rápida de gasto en diálogo del detalle (`?action=add-expense` vía nuqs); categorías + POST expenses; foto diferida a spec 09 |
| `FuelForm` | `features/vehicles/fuel-form/fuel-form.tsx` | Alta rápida de tanqueo en diálogo del detalle (`?action=add-fuel` vía nuqs); total estimado + POST fuel-logs |
| `IncomeForm` | `features/vehicles/income-form/income-form.tsx` | Alta rápida de ingreso en diálogo del detalle (`?action=add-income` vía nuqs); actividades + POST incomes |
| `VehicleReminders` | `features/vehicles/reminders/vehicle-reminders.tsx` | Recordatorios y costos recurrentes en `/vehicles/[id]/reminders`; alta en diálogo (nuqs); completar vía PUT |
| `ReminderForm` | `features/vehicles/reminders/reminder-form.tsx` | Alta de reminder (fecha y/o km) |
| `RecurringCostForm` | `features/vehicles/reminders/recurring-cost-form.tsx` | Alta básica de costo recurrente |
| `VehicleReports` | `features/vehicles/reports/vehicle-reports.tsx` | Reportes en `/reports`: vehículo + mes/año, summary API, desglose por categoría, listas filtradas |
