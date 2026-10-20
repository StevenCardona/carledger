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
| `FormDialog` | `shared/components/form-dialog.tsx` | Shell scrollable estándar para formularios de captura/edición |
| `CaptureFormShell` | `shared/components/capture-form-shell.tsx` | Header + loading/error de catálogo + children en success |
| `QueryErrorState` | `shared/components/query-error-state.tsx` | Error / reintento; `variant="card"` (lista, detalle, Home) o `page` (ProfileGate); onboarding usa card |
| `Switch` | `shared/components/ui/switch.tsx` | Switch shadcn (Radix); ON usa `bg-primary` |
| `Toaster` | `shared/components/ui/sonner.tsx` | Toasts (Sonner), tema claro |
| `AuthScreen` | `features/auth/auth-screen.tsx` | Layout partido auth (marketing + Clerk); sin tabs propias |
| `AuthMarketingPanelView` | `features/auth/components/auth-marketing-panel.view.tsx` | Panel lavanda; centrado en móvil |
| `ProtectedRoute` | `shared/guards/protected-route.tsx` | Gate de sesión Clerk (cliente) |
| `ProfileGate` | `shared/guards/profile-gate.tsx` | Redirect a `/onboarding` si el perfil está incompleto; error de red vía `QueryErrorState` page |
| `OnboardingScreen` | `features/onboarding/onboarding-screen.tsx` | Formulario post-login (departamento + ciudad, teléfono, consentimiento) |
| `AppShell` | `shared/layout/app-shell.tsx` | Shell autenticado; pie con `SidebarAccount` |
| `SidebarAccount` | `shared/layout/sidebar-account.tsx` | Nombre + email; fila completa abre `UserButton` |
| `APP_ROUTES` / nav items | `shared/layout/navigation.ts` | Rutas y ítems de sidebar / barra móvil |
| `PageHeader` | `shared/components/page-header.tsx` | Título + descripción + slot de acciones |
| `FieldLabel` / `RequiredMark` | `shared/components/field-label.tsx` | Label de formulario; `required` añade `*` rojo (`text-destructive`) |
| `SearchableSelect` | `shared/components/searchable-select.tsx` | Combobox escribible: filtra opciones (sin tildes), teclado Arrow/Enter/Escape; shell de input del design system |
| `MoneyText` / `formatMoneyAmount` | `shared/components/money-text.tsx` | Formato COP y tonos semánticos |
| `MetricCard` | `shared/components/metric-card.tsx` | KPI (label, icono, Number, footer) |
| `EfficiencyMetricsCard` | `features/vehicles/vehicle-detail/components/efficiency-metrics-card.tsx` | KPI partido: costo/km + rendimiento (detalle de vehículo) |
| `FilterChips` | `shared/components/filter-chips.tsx` | Pills de filtro (primario / outline) |
| `VehicleSummaryCard` | `shared/components/vehicle-summary-card.tsx` | Tarjeta de vehículo clickable completa → detalle; foto, placa, métricas del mes |
| `AddVehicleCard` | `shared/components/add-vehicle-card.tsx` | Tarjeta punteada de alta |
| `StatusBadge` | `shared/components/status-badge.tsx` | Pill de estado con tonos semánticos |
| `VehiclePhoto` | `shared/components/vehicle-photo.tsx` | Foto del vehículo (`src`/`photoUrl`) o placeholder con icono |
| `RemindersCard` | `shared/components/reminders-card.tsx` | Próximos vencimientos con chips de urgencia; slot opcional `rowAction` por fila |
| `TransactionRow` | `shared/components/transaction-row.tsx` | Fila de evento / historial; slots opcionales `titleAccessory` (adjunto) y `actions` (editar/eliminar) |
| `CategoryBarChart` | `shared/components/category-bar-chart.tsx` | Barras CSS apiladas por categoría (sin lib de charts) |
| `VehicleList` | `features/vehicles/vehicle-list/vehicle-list.tsx` | Lista / main de vehículos (smart + view) |
| `VehicleDetail` | `features/vehicles/vehicle-detail/vehicle-detail.tsx` | Detalle (smart + view): summary, pestañas gastos/combustible/ingresos, foto, baja con confirmación, preview de adjunto en gasto |
| `AttachmentPreviewDialog` | `features/vehicles/vehicle-detail/components/attachment-preview-dialog.tsx` | Modal preview de factura/foto (`GET /attachments/{id}`) |
| `DetailMovementTabs` | `features/vehicles/vehicle-detail/components/detail-movement-tabs.tsx` | Pestañas gastos / combustible / ingresos del detalle |
| `VehicleForm` | `features/vehicles/vehicle-form/vehicle-form.tsx` | Wizard alta/edición (Tipo → Ficha → Legal); clase con `FilterChips`; catálogo y Legal con `SearchableSelect` (color + Multicolor; matrícula depto→ciudad) |
| `ExpenseForm` | `features/vehicles/capture/expense/expense-form.tsx` | Alta/edición de gasto en diálogo; categorías + POST/PUT expenses; foto opcional vía `POST /attachments` |
| `FuelForm` | `features/vehicles/capture/fuel/fuel-form.tsx` | Alta rápida de tanqueo en diálogo del detalle (`?action=add-fuel` vía nuqs); total estimado + POST fuel-logs |
| `IncomeForm` | `features/vehicles/capture/income/income-form.tsx` | Alta/edición de ingreso en diálogo; actividades + POST/PUT incomes |
| `VehicleReminders` | `features/vehicles/reminders/vehicle-reminders.tsx` | Recordatorios y costos recurrentes en `/vehicles/[id]/reminders`; alta en diálogo (nuqs); completar vía PUT |
| `ReminderForm` | `features/vehicles/reminders/reminder-form.tsx` | Alta de reminder (fecha y/o km) |
| `RecurringCostForm` | `features/vehicles/reminders/recurring-cost-form.tsx` | Alta básica de costo recurrente |
| `HomeDashboard` | `features/home/home-dashboard.tsx` | Home `/`: dashboard de control (flota o vehículo), KPIs, comparativo, gráficas, vencimientos, movimientos |
