import type { IVehicleReminderApiItem } from "@/features/vehicles/shared/types/vehicle-reminder";
import { REMINDER_TYPE_OPTIONS } from "@/features/vehicles/reminders/types/reminder-form-schema";
import type {
  IReminderRow,
  ReminderUrgency,
} from "@/shared/components/reminders-card";

const MS_PER_DAY = 24 * 60 * 60 * 1000;

/**
 * Maps an API reminder to a RemindersCard row with design-system urgency chips.
 */
export function mapReminderToRow(
  reminder: IVehicleReminderApiItem,
  currentOdometer: number,
  options?: { actionLabel?: string; actionHref?: string },
): IReminderRow {
  const title =
    REMINDER_TYPE_OPTIONS.find((option) => option.value === reminder.type)
      ?.label ?? reminder.type;

  const { dueLabel, statusLabel, urgency } = describeReminder(
    reminder,
    currentOdometer,
  );

  return {
    id: reminder.id,
    title,
    dueLabel,
    statusLabel,
    urgency,
    actionLabel: options?.actionLabel,
    actionHref: options?.actionHref,
  };
}

function describeReminder(
  reminder: IVehicleReminderApiItem,
  currentOdometer: number,
): { dueLabel: string; statusLabel: string; urgency: ReminderUrgency } {
  if (reminder.status === "completed") {
    return {
      dueLabel: dueSummary(reminder),
      statusLabel: "Completado",
      urgency: "ok",
    };
  }
  if (reminder.status === "cancelled") {
    return {
      dueLabel: dueSummary(reminder),
      statusLabel: "Cancelado",
      urgency: "soon",
    };
  }

  if (reminder.dueDate) {
    const days = daysUntil(reminder.dueDate);
    const urgency = urgencyFromDays(days);
    return {
      dueLabel: `Vence el ${formatDateLabel(reminder.dueDate)}`,
      statusLabel: statusFromDays(days),
      urgency,
    };
  }

  if (reminder.dueOdometer != null) {
    const remaining = reminder.dueOdometer - currentOdometer;
    return {
      dueLabel: `A los ${formatKm(reminder.dueOdometer)}`,
      statusLabel: statusFromKm(remaining),
      urgency: urgencyFromKm(remaining),
    };
  }

  return {
    dueLabel: "Sin disparador",
    statusLabel: "Pendiente",
    urgency: "soon",
  };
}

function dueSummary(reminder: IVehicleReminderApiItem): string {
  if (reminder.dueDate) {
    return `Vence el ${formatDateLabel(reminder.dueDate)}`;
  }
  if (reminder.dueOdometer != null) {
    return `A los ${formatKm(reminder.dueOdometer)}`;
  }
  return "Sin disparador";
}

function daysUntil(isoDate: string): number {
  const [year, month, day] = isoDate.split("-").map(Number);
  const due = Date.UTC(year, month - 1, day);
  const today = new Date();
  const start = Date.UTC(
    today.getFullYear(),
    today.getMonth(),
    today.getDate(),
  );
  return Math.round((due - start) / MS_PER_DAY);
}

function urgencyFromDays(days: number): ReminderUrgency {
  if (days <= 7) {
    return "urgent";
  }
  if (days <= 60) {
    return "soon";
  }
  return "ok";
}

function statusFromDays(days: number): string {
  if (days < 0) {
    const overdue = Math.abs(days);
    return overdue === 1 ? "Vencido hace 1 día" : `Vencido hace ${overdue} días`;
  }
  if (days === 0) {
    return "Vence hoy";
  }
  return days === 1 ? "En 1 día" : `En ${days} días`;
}

function urgencyFromKm(remaining: number): ReminderUrgency {
  if (remaining <= 500) {
    return "urgent";
  }
  if (remaining <= 2000) {
    return "soon";
  }
  return "ok";
}

function statusFromKm(remaining: number): string {
  if (remaining < 0) {
    return `Pasó por ${formatKm(Math.abs(remaining))}`;
  }
  if (remaining === 0) {
    return "En el odómetro actual";
  }
  return `Faltan ${formatKm(remaining)}`;
}

function formatDateLabel(isoDate: string): string {
  const [year, month, day] = isoDate.split("-").map(Number);
  const date = new Date(year, month - 1, day);
  return new Intl.DateTimeFormat("es-CO", {
    day: "numeric",
    month: "short",
    year: "numeric",
  }).format(date);
}

function formatKm(value: number): string {
  return `${new Intl.NumberFormat("es-CO").format(value)} km`;
}
