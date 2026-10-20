import axios, { type AxiosInstance, type AxiosRequestConfig } from "axios";

import type { IApiEnvelope } from "@/types/api";

type AuthTokenGetter = () => Promise<string | null>;

const isDevApiTrace = process.env.NODE_ENV === "development";

/**
 * API failure with optional message code from the envelope.
 */
export class ApiRequestError extends Error {
  readonly code: string | undefined;

  constructor(message: string, code?: string) {
    super(message);
    this.name = "ApiRequestError";
    this.code = code;
  }
}

/**
 * Shared HTTP agent for web-services.
 * Unwraps `{ data, messages, statusCode }` and centralizes API error messages.
 * Feature `api/` modules only call get/put/post/patch/delete with a URL (and body).
 */
class ApiAgent {
  private readonly axios: AxiosInstance;
  private authTokenGetter: AuthTokenGetter | null = null;

  constructor() {
    this.axios = axios.create({
      baseURL: process.env.NEXT_PUBLIC_API_URL,
      headers: {
        "Content-Type": "application/json",
      },
    });

    this.axios.interceptors.request.use(async (config) => {
      let hasToken = false;
      if (this.authTokenGetter) {
        const token = await this.authTokenGetter();
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
          hasToken = true;
        }
      }

      if (isDevApiTrace) {
        const method = (config.method ?? "get").toUpperCase();
        const url = `${config.baseURL ?? ""}${config.url ?? ""}`;
        console.info("[api] loading", { method, url, hasToken });
      }

      return config;
    });
  }

  /**
   * Registers the Clerk session token getter used by the request interceptor.
   * Pass null to clear (e.g. on provider unmount).
   */
  setAuthTokenGetter(getter: AuthTokenGetter | null): void {
    this.authTokenGetter = getter;
  }

  get<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    return this.request<T>(() => this.axios.get<IApiEnvelope<T>>(url, config));
  }

  put<T>(url: string, body?: unknown, config?: AxiosRequestConfig): Promise<T> {
    return this.request<T>(() =>
      this.axios.put<IApiEnvelope<T>>(url, body, config),
    );
  }

  post<T>(url: string, body?: unknown, config?: AxiosRequestConfig): Promise<T> {
    return this.request<T>(() =>
      this.axios.post<IApiEnvelope<T>>(url, body, config),
    );
  }

  /**
   * Multipart upload. Clears the JSON Content-Type so the boundary is set.
   */
  postFormData<T>(url: string, formData: FormData): Promise<T> {
    return this.request<T>(() =>
      this.axios.post<IApiEnvelope<T>>(url, formData, {
        transformRequest: [
          (data, headers) => {
            if (typeof FormData !== "undefined" && data instanceof FormData) {
              delete headers["Content-Type"];
            }
            return data;
          },
        ],
      }),
    );
  }

  patch<T>(
    url: string,
    body?: unknown,
    config?: AxiosRequestConfig,
  ): Promise<T> {
    return this.request<T>(() =>
      this.axios.patch<IApiEnvelope<T>>(url, body, config),
    );
  }

  delete<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    return this.request<T>(() =>
      this.axios.delete<IApiEnvelope<T>>(url, config),
    );
  }

  private async request<T>(
    execute: () => Promise<{ data: IApiEnvelope<T>; status: number }>,
  ): Promise<T> {
    try {
      const { data: envelope, status } = await execute();
      if (isDevApiTrace) {
        // Do not log response bodies (may include short-lived attachment URLs/tokens).
        console.info("[api] loaded", {
          status,
          statusCode: envelope.statusCode,
          hasData: envelope.data != null,
          messageCount: envelope.messages?.length ?? 0,
        });
      }
      if (envelope.data === null || envelope.data === undefined) {
        // Soft-deletes and some mutations return an empty envelope body.
        if (status >= 200 && status < 300) {
          return undefined as T;
        }
        throw new ApiRequestError(
          envelope.messages[0]?.text ?? "La respuesta del servidor está vacía.",
          envelope.messages[0]?.code,
        );
      }
      return envelope.data;
    } catch (error) {
      if (error instanceof ApiRequestError) {
        throw error;
      }
      if (isDevApiTrace) {
        const status = axios.isAxiosError(error)
          ? error.response?.status
          : undefined;
        console.info("[api] failed", {
          status,
          message: resolveApiErrorMessage(error),
        });
      }
      const resolved = resolveApiError(error);
      throw new ApiRequestError(resolved.message, resolved.code);
    }
  }
}

const NETWORK_ERROR_MESSAGE =
  "No pudimos conectar con el servidor. Revisa tu conexión o que el API esté en marcha.";

function isAxiosNetworkError(error: unknown): boolean {
  if (!axios.isAxiosError(error)) {
    return false;
  }
  if (error.response) {
    return false;
  }
  const code = error.code ?? "";
  if (code === "ERR_NETWORK" || code === "ECONNABORTED" || code === "ETIMEDOUT") {
    return true;
  }
  const message = (error.message ?? "").toLowerCase();
  return (
    message === "network error"
    || message.includes("timeout")
    || message.includes("network error")
  );
}

function resolveApiError(error: unknown): { message: string; code?: string } {
  if (isAxiosNetworkError(error)) {
    return { message: NETWORK_ERROR_MESSAGE, code: "NETWORK_ERROR" };
  }
  if (axios.isAxiosError(error)) {
    const envelope = error.response?.data as IApiEnvelope<unknown> | undefined;
    const fromApi = envelope?.messages?.[0];
    if (fromApi?.text) {
      return { message: fromApi.text, code: fromApi.code };
    }
    if (error.message) {
      return { message: error.message };
    }
  }
  if (error instanceof Error && error.message) {
    if (error.message.toLowerCase() === "network error") {
      return { message: NETWORK_ERROR_MESSAGE, code: "NETWORK_ERROR" };
    }
    return { message: error.message };
  }
  return { message: "No se pudo completar la solicitud." };
}

function resolveApiErrorMessage(error: unknown): string {
  return resolveApiError(error).message;
}

export const apiAgent = new ApiAgent();
