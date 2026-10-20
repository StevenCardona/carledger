"use client";

import { useQuery } from "@tanstack/react-query";
import type { JSX } from "react";

import { getAttachment } from "@/features/vehicles/shared/api/get-attachment";
import { Button } from "@/shared/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";

export interface IAttachmentPreviewDialogProps {
  attachmentId: string | null;
  onClose: () => void;
}

function isImageContentType(contentType: string): boolean {
  return contentType.toLowerCase().startsWith("image/");
}

/**
 * Modal preview for an expense invoice/photo (image inline; PDF via open link).
 */
export function AttachmentPreviewDialog({
  attachmentId,
  onClose,
}: IAttachmentPreviewDialogProps): JSX.Element {
  const query = useQuery({
    queryKey: ["attachment", attachmentId],
    queryFn: () => getAttachment(attachmentId!),
    enabled: Boolean(attachmentId),
  });

  const open = Boolean(attachmentId);
  const attachment = query.data;
  const isImage = attachment ? isImageContentType(attachment.contentType) : false;

  return (
    <Dialog
      open={open}
      onOpenChange={(next) => {
        if (!next) {
          onClose();
        }
      }}
    >
      <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
        <DialogHeader>
          <DialogTitle>Adjunto</DialogTitle>
          <DialogDescription>
            Factura o archivo asociado al gasto.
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

        {attachment && isImage ? (
          // eslint-disable-next-line @next/next/no-img-element -- signed blob URL
          <img
            src={attachment.url}
            alt="Vista previa del adjunto"
            className="max-h-[24rem] w-full rounded-xl object-contain bg-muted"
          />
        ) : null}

        {attachment && !isImage ? (
          <p className="text-sm text-muted-foreground">
            Este archivo no se puede previsualizar aquí (
            {attachment.contentType}). Ábrelo en una pestaña nueva.
          </p>
        ) : null}

        <DialogFooter className="gap-2 sm:gap-0">
          {attachment ? (
            <Button asChild variant="outline">
              <a href={attachment.url} target="_blank" rel="noreferrer">
                Abrir
              </a>
            </Button>
          ) : null}
          <Button type="button" variant="secondary" onClick={onClose}>
            Cerrar
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
