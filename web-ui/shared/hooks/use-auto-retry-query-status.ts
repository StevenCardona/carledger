"use client";

import { useCallback, useEffect, useState } from "react";

export type AutoRetryQueryStatus =
  | "loading"
  | "success"
  | "empty"
  | "error_retry"
  | "error";

export interface IAutoRetryQueryLike {
  isLoading: boolean;
  isFetching: boolean;
  isError: boolean;
  isSuccess: boolean;
  data: unknown;
  error: unknown;
  refetch: () => unknown;
}

export interface IUseAutoRetryQueryStatusOptions {
  /** Treat success with empty array as "empty". Default true when data is array. */
  isEmpty?: (data: unknown) => boolean;
  autoRetryMs?: number;
}

/**
 * Shared loading → auto-retry → error → success/empty status machine for list/detail.
 */
export function useAutoRetryQueryStatus(
  query: IAutoRetryQueryLike,
  options: IUseAutoRetryQueryStatusOptions = {},
): {
  status: AutoRetryQueryStatus;
  errorMessage: string | undefined;
  onRetry: () => void;
} {
  const { autoRetryMs = 900, isEmpty } = options;
  const [status, setStatus] = useState<AutoRetryQueryStatus>("loading");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [reloadToken, setReloadToken] = useState(0);

  useEffect(() => {
    if (query.isLoading || (query.isFetching && !query.data)) {
      setStatus("loading");
      return;
    }

    if (query.isError) {
      if (!autoRetryDone) {
        setStatus("error_retry");
        setErrorMessage(
          query.error instanceof Error
            ? query.error.message
            : "Reintentando automáticamente…",
        );
        const timer = window.setTimeout(() => {
          setAutoRetryDone(true);
          void query.refetch();
        }, autoRetryMs);
        return () => window.clearTimeout(timer);
      }
      setStatus("error");
      setErrorMessage(
        query.error instanceof Error
          ? query.error.message
          : "No se pudo cargar la información.",
      );
      return;
    }

    if (query.isSuccess) {
      setAutoRetryDone(false);
      const empty =
        isEmpty?.(query.data) ??
        (Array.isArray(query.data) && query.data.length === 0);
      setStatus(empty ? "empty" : "success");
      setErrorMessage(undefined);
    }
  }, [
    autoRetryDone,
    autoRetryMs,
    isEmpty,
    query,
    query.data,
    query.error,
    query.isError,
    query.isFetching,
    query.isLoading,
    query.isSuccess,
    reloadToken,
  ]);

  const onRetry = useCallback(() => {
    setAutoRetryDone(false);
    setReloadToken((value) => value + 1);
    void query.refetch();
  }, [query]);

  return { status, errorMessage, onRetry };
}
