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
| `SidebarAggregateConsent` | `shared/layout/sidebar-aggregate-consent.tsx` | F1-07 interruptor C2 «Datos anónimos: activado/desactivado» en pie del sidebar |
| `APP_ROUTES` / nav items | `shared/layout/navigation.ts` | Rutas y ítems de sidebar / barra móvil (`/fleets`) |
| `ProviderAutocomplete` | `shared/components/provider-autocomplete.tsx` | Autocompletado GET/POST `/providers` (taller o estación); texto libre + sugerencias |
| `PageHeader` | `shared/components/page-header.tsx` | Título + descripción + slot de acciones |
| `FieldLabel` / `RequiredMark` | `shared/components/field-label.tsx` | Label de formulario; `required` añade `*` rojo (`text-destructive`) |
| `SearchableSelect` | `shared/components/searchable-select.tsx` | Combobox escribible: filtra opciones (sin tildes), teclado Arrow/Enter/Escape; shell de input del design system |
| `formatCop` | `shared/lib/format-cop.ts` | Formato COP §6.4 (`$1.220.965`, `−$…` / `+$…`) |
| `glossary-labels` | `shared/lib/glossary-labels.ts` | Etiquetas ES para códigos internos (periodos, conceptos, urgencia, resultado) |
| `MoneyText` / `formatMoneyAmount` | `shared/components/money-text.tsx` | Usa `formatCop`; prop `signed` para listas mixtas |
| `SoftWarning` | `shared/components/soft-warning.tsx` | Aviso ámbar + «Guardar de todos modos» (UX-11) |
| `PendientesCard` | `shared/components/pendientes-card.tsx` | Lista de pendientes con urgencia y Hecho; sustituye RemindersCard en pantallas activas |
| `MetricCard` | `shared/components/metric-card.tsx` | KPI (label, icono, Number, footer) |
| `EfficiencyMetricsCard` | `features/vehicles/vehicle-detail/components/efficiency-metrics-card.tsx` | KPI partido: costo/km + rendimiento (detalle de vehículo) |
| `FilterChips` | `shared/components/filter-chips.tsx` | Pills de filtro (primario / outline) |
| `VehicleSummaryCard` | `shared/components/vehicle-summary-card.tsx` | Tarjeta de vehículo clickable completa → detalle; foto, placa, métricas del mes |
| `AddVehicleCard` | `shared/components/add-vehicle-card.tsx` | Tarjeta punteada de alta |
| `StatusBadge` | `shared/components/status-badge.tsx` | Pill de estado con tonos semánticos |
| `VehiclePhoto` | `shared/components/vehicle-photo.tsx` | Foto del vehículo (`src`/`photoUrl`) o placeholder con icono |
| `RemindersCard` | `shared/components/reminders-card.tsx` | Legacy; preferir `PendientesCard` |
| `TransactionRow` | `shared/components/transaction-row.tsx` | Fila de evento / historial; slots opcionales `titleAccessory` (adjunto) y `actions` (editar/eliminar) |
| `CategoryBarChart` | `shared/components/category-bar-chart.tsx` | Barras CSS apiladas por categoría (sin lib de charts) |
| `VehicleList` | `features/vehicles/vehicle-list/vehicle-list.tsx` | Lista / main de vehículos (smart + view) |
| `VehicleDetail` | `features/vehicles/vehicle-detail/vehicle-detail.tsx` | Detalle (smart + view): Resumen (reserva mensual), pestañas, Ficha con estado reglamentario, miembros, pólizas, eventos, schedules y shells 22–25 |
| `RegulatoryStatusSection` | `features/vehicles/vehicle-detail/components/regulatory-status-section.tsx` | F1-06 pico y placa + vencimientos SOAT/tecno en Ficha |
| `VehicleMembersSection` | `features/vehicles/vehicle-detail/components/vehicle-members-section.tsx` | B-01 Personas con acceso; invitar (copiar / WhatsApp); quitar acceso |
| `VehiclePoliciesSection` | `features/vehicles/vehicle-detail/components/vehicle-policies-section.tsx` | B-05 Seguros y pólizas; listado + alta simple |
| `VehicleEventsSection` | `features/vehicles/vehicle-detail/components/vehicle-events-section.tsx` | B-06 Eventos importantes; listado + agregar |
| `VehicleAnnualCostCard` | `features/vehicles/vehicle-detail/components/vehicle-annual-cost-card.tsx` | B-08 reserva mensual + desglose en Resumen |
| `VehicleIncomeSchedulesSection` | `features/vehicles/vehicle-detail/components/vehicle-income-schedules-section.tsx` | B-07 ingresos repetidos; Detener |
| `VehicleExpansionShells` | `features/vehicles/vehicle-detail/components/vehicle-expansion-shells.tsx` | Estados vacíos Ficha para plan, salud, importación, ficha compradores (22–25) |
| `AcceptInvitationScreen` | `features/invitations/accept-invitation-screen.tsx` | `/invitations/{token}/accept` → POST API |
| `FleetsScreen` | `features/fleets/fleets-screen.tsx` | B-02 listar/crear/eliminar flotas |
| `AttachmentPreviewDialog` | `features/vehicles/vehicle-detail/components/attachment-preview-dialog.tsx` | Modal preview de factura/foto (`GET /attachments/{id}`) |
| `DetailMovementTabs` | `features/vehicles/vehicle-detail/components/detail-movement-tabs.tsx` | **Línea base; Fase 1 → Historial unificado + chips.** Pestañas gastos / combustible / ingresos |
| `VehicleForm` | `features/vehicles/vehicle-form/vehicle-form.tsx` | UX-08: alta una pantalla; edición Datos · Uso · Ficha |
| `ExpenseForm` | `features/vehicles/capture/expense/expense-form.tsx` | Conceptos (`conceptCode`); botones §6.3 |
| `FuelForm` | `features/vehicles/capture/fuel/fuel-form.tsx` | Alta/edición tanqueo (POST/PUT fuel-logs); monto + galones |
| `IncomeForm` | `features/vehicles/capture/income/income-form.tsx` | Sin actividad/periodo obligatorios; interruptor «Se repite» → income-schedules |
| `PendientesScreen` | `features/pendientes/pendientes-screen.tsx` | `/pendientes` + tab detalle; Hecho / complete |
| `HomeDashboard` | `features/home/home-dashboard.tsx` | `GET /dashboard` + movimientos + Lo que viene |
