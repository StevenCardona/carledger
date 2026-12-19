"use client";

import type { JSX, ReactNode } from "react";

import { Button } from "@/shared/components/ui/button";
import {
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";

export type CaptureCatalogStatus = "loading" | "success" | "error";

export interface ICaptureFormShellProps {
  title: string;
  description: string;
  catalogStatus: CaptureCatalogStatus;
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  children: ReactNode;
}

/**
 * Shared dialog form chrome: header, catalog loading/error, success children.
 */
export function CaptureFormShell({
  title,
  description,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  children,
}: ICaptureFormShellProps): JSX.Element {
  return (
    <div className="space-y-4">
      <DialogHeader>
        <DialogTitle>{title}</DialogTitle>
        <DialogDescription>
          {description}
          <span className="sr-only">
            {" "}
            Los campos con asterisco son obligatorios.
          </span>
        </DialogDescription>
      </DialogHeader>

      {catalogStatus === "loading" ? (
        <div className="space-y-3">
          <Skeleton className="h-4 w-28" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-4 w-20" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {catalogStatus === "error" ? (
        <div className="space-y-3">
          <p className="text-sm text-destructive">
            {catalogErrorMessage ?? "No se pudieron cargar los datos del formulario."}
          </p>
          <Button type="button" variant="outline" onClick={onRetryCatalog}>
            Reintentar
          </Button>
        </div>
      ) : null}

      {catalogStatus === "success" ? children : null}
    </div>
  );
}
