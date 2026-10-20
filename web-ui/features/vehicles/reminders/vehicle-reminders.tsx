"use client";

import { useMemo, useState, type JSX } from "react";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useQueryState } from "nuqs";
import { toast } from "sonner";

import { updateReminder } from "@/features/vehicles/reminders/api/update-reminder";
import {
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_REMINDERS_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { mapReminderToRow } from "@/features/vehicles/shared/lib/map-reminder-to-row";
import { reminderPageActionParser } from "@/features/vehicles/reminders/constants/reminder-page-action-parsers";
import {
  REMINDER_PAGE_ACTION_ADD,
  REMINDER_PAGE_ACTION_ADD_COST,
  REMINDER_PAGE_ACTION_QUERY_KEY,
} from "@/features/vehicles/reminders/constants/reminder-page-actions";
import { useVehicleRecurringCosts } from "@/features/vehicles/reminders/hooks/use-vehicle-recurring-costs";
import { useVehicleReminders } from "@/features/vehicles/reminders/hooks/use-vehicle-reminders";
import { RecurringCostForm } from "@/features/vehicles/reminders/recurring-cost-form";
import { ReminderForm } from "@/features/vehicles/reminders/reminder-form";
import {
  VehicleRemindersView,
  type VehicleRemindersStatus,
} from "@/features/vehicles/reminders/vehicle-reminders.view";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";
import {
  Dialog,
  DialogContent,
} from "@/shared/components/ui/dialog";

interface IVehicleRemindersProps {
  vehicleId: string;
}

/**
 * Smart reminders screen: list, create, complete, and recurring costs.
 */
export function VehicleReminders({
  vehicleId,
}: IVehicleRemindersProps): JSX.Element {
  const queryClient = useQueryClient();
  const [action, setAction] = useQueryState(
    REMINDER_PAGE_ACTION_QUERY_KEY,
    reminderPageActionParser,
  );
  const [completingId, setCompletingId] = useState<string | null>(null);

  const detailQuery = useVehicleDetail(vehicleId, true);
  const remindersQuery = useVehicleReminders(vehicleId, true);
  const costsQuery = useVehicleRecurringCosts(vehicleId, true);

  const currentOdometer = detailQuery.data?.currentOdometer ?? 0;
  const vehicleLabel = detailQuery.data
    ? `${detailQuery.data.makeName} ${detailQuery.data.modelName}`
    : "tu vehículo";

  const pendingRows = useMemo(() => {
    const items = remindersQuery.data ?? [];
    return items
      .filter((item) => item.status === "pending")
      .map((item) => mapReminderToRow(item, currentOdometer));
  }, [currentOdometer, remindersQuery.data]);

  const completedRows = useMemo(() => {
    const items = remindersQuery.data ?? [];
    return items
      .filter((item) => item.status === "completed")
      .map((item) => mapReminderToRow(item, currentOdometer));
  }, [currentOdometer, remindersQuery.data]);

  const completeMutation = useMutation({
    mutationFn: async (reminderId: string) => {
      const reminder = (remindersQuery.data ?? []).find(
        (item) => item.id === reminderId,
      );
      if (!reminder) {
        throw new ApiRequestError("Recordatorio no encontrado.");
      }
      return updateReminder(reminderId, {
        type: reminder.type,
        dueDate: reminder.dueDate,
        dueOdometer: reminder.dueOdometer,
        status: "completed",
        notes: reminder.notes,
      });
    },
    onMutate: (reminderId) => {
      setCompletingId(reminderId);
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: [...VEHICLE_REMINDERS_QUERY_KEY, vehicleId],
      });
      await queryClient.invalidateQueries({
        queryKey: [...VEHICLE_DETAIL_QUERY_KEY, vehicleId],
      });
      toast.success("Recordatorio completado.");
    },
    onError: (error) => {
      const message =
        error instanceof ApiRequestError
          ? error.message
          : "No se pudo completar el recordatorio.";
      toast.error(message);
    },
    onSettled: () => {
      setCompletingId(null);
    },
  });

  const status: VehicleRemindersStatus = (() => {
    if (detailQuery.isError) {
      const code =
        detailQuery.error instanceof ApiRequestError
          ? detailQuery.error.code
          : undefined;
      if (code === "VEHICLE_NOT_FOUND" || code === "NOT_FOUND") {
        return "not_found";
      }
      return "error";
    }
    if (
      detailQuery.isLoading ||
      remindersQuery.isLoading ||
      costsQuery.isLoading
    ) {
      return "loading";
    }
    if (remindersQuery.isError || costsQuery.isError) {
      return "error";
    }
    const hasReminders = (remindersQuery.data?.length ?? 0) > 0;
    const hasCosts = (costsQuery.data?.length ?? 0) > 0;
    if (!hasReminders && !hasCosts) {
      return "empty";
    }
    return "success";
  })();

  const errorMessage =
    (detailQuery.error instanceof ApiRequestError
      ? detailQuery.error.message
      : undefined) ??
    (remindersQuery.error instanceof ApiRequestError
      ? remindersQuery.error.message
      : undefined) ??
    (costsQuery.error instanceof ApiRequestError
      ? costsQuery.error.message
      : undefined);

  const closeAction = () => {
    void setAction(null);
  };

  return (
    <>
      <VehicleRemindersView
        status={status}
        vehicleId={vehicleId}
        vehicleLabel={vehicleLabel}
        pendingRows={pendingRows}
        completedRows={completedRows}
        recurringCosts={costsQuery.data ?? []}
        completingId={completingId}
        errorMessage={errorMessage}
        onRetry={() => {
          void detailQuery.refetch();
          void remindersQuery.refetch();
          void costsQuery.refetch();
        }}
        onAddReminder={() => {
          void setAction(REMINDER_PAGE_ACTION_ADD);
        }}
        onAddRecurringCost={() => {
          void setAction(REMINDER_PAGE_ACTION_ADD_COST);
        }}
        onComplete={(reminderId) => {
          completeMutation.mutate(reminderId);
        }}
      />

      <Dialog
        open={action === REMINDER_PAGE_ACTION_ADD}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {action === REMINDER_PAGE_ACTION_ADD ? (
            <ReminderForm vehicleId={vehicleId} onClose={closeAction} />
          ) : null}
        </DialogContent>
      </Dialog>

      <Dialog
        open={action === REMINDER_PAGE_ACTION_ADD_COST}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {action === REMINDER_PAGE_ACTION_ADD_COST ? (
            <RecurringCostForm vehicleId={vehicleId} onClose={closeAction} />
          ) : null}
        </DialogContent>
      </Dialog>
    </>
  );
}
