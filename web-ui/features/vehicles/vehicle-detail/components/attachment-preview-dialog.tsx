"use client";

import { useQuery } from "@tanstack/react-query";
import type { JSX } from "react";

import { getAttachment } from "@/features/vehicles/shared/api/get-attachment";
import { ATTACHMENT_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import { FormDialog } from "@/shared/components/form-dialog";
import { Button } from "@/shared/components/ui/button";
import {
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { assertSafeMediaUrl } from "@/shared/lib/assert-safe-media-url";

export interface IAttachmentPreviewDialogProps {
  attachmentId: string | null;
  onClose: () => void;
}

function isImageContentType(contentType: string): boolean {
  return contentType.toLowerCase().startsWith("image/");
}

/**
 * Modal preview for an expense receipt photo (image inline; legacy files via open).
 */
export function AttachmentPreviewDialog({
  attachmentId,
  onClose,
}: IAttachmentPreviewDialogProps): JSX.Element {
  const query = useQuery({
    queryKey: [...ATTACHMENT_QUERY_KEY, attachmentId],
    queryFn: () => getAttachment(attachmentId!),
    enabled: Boolean(attachmentId),
  });

  const open = Boolean(attachmentId);
  const attachment = query.data;
  const isImage = attachment ? isImageContentType(attachment.contentType) : false;
  const safeUrl = assertSafeMediaUrl(attachment?.url);

  return (
    <FormDialog
      open={open}
      onOpenChange={(next) => {
        if (!next) {
          onClose();
        }
      }}
    >
        <DialogHeader>
          <DialogTitle>Foto del gasto</DialogTitle>
          <DialogDescription>
            Vista previa de la factura o foto asociada al gasto.
          </DialogDescription>
        </DialogHeader>

        {query.isLoading ? (
          <Skeleton className="aspect-[4/3] w-full rounded-xl" />
        ) : null}

        {query.isError ? (
          <p className="text-sm text-destructive" role="alert">
            {query.error instanceof Error
              ? query.error.message
              : "No se pudo cargar el adjunto."}
          </p>
        ) : null}

        {attachment && isImage && safeUrl ? (
          <div className="flex items-center justify-center overflow-hidden rounded-xl bg-muted">
            {/* eslint-disable-next-line @next/next/no-img-element -- signed blob URL */}
            <img
              src={safeUrl}
              alt="Vista previa de la foto del gasto"
              className="max-h-[min(24rem,60vh)] w-full object-contain"
            />
          </div>
        ) : null}

        {attachment && isImage && !safeUrl ? (
          <p className="rounded-xl bg-muted px-4 py-6 text-sm text-muted-foreground">
            La URL del adjunto no es segura para previsualizar.
          </p>
        ) : null}

        {attachment && !isImage ? (
          <p className="rounded-xl bg-muted px-4 py-6 text-sm text-muted-foreground">
            Este archivo no se puede previsualizar aquí (
            {attachment.contentType}). Ábrelo en una pestaña nueva.
          </p>
        ) : null}

        <DialogFooter className="gap-2 sm:gap-2">
          <Button type="button" variant="outline" onClick={onClose}>
            Cerrar
          </Button>
          {safeUrl ? (
            <Button asChild>
              <a href={safeUrl} target="_blank" rel="noreferrer">
                Abrir
              </a>
            </Button>
          ) : null}
        </DialogFooter>
    </FormDialog>
  );
}
