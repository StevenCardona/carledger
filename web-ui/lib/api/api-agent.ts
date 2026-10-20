import axios, { type AxiosInstance, type AxiosRequestConfig } from "axios";

import type { IApiEnvelope } from "@/types/api";

type AuthTokenGetter = () => Promise<string | null>;

const isDevApiTrace = process.env.NODE_ENV === "development";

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
        console.info("[api] loaded", {
          status,
          statusCode: envelope.statusCode,
          data: envelope.data,
          messages: envelope.messages,
        });
      }
      if (envelope.data === null || envelope.data === undefined) {
        throw new Error(
          envelope.messages[0]?.text ?? "La respuesta del servidor está vacía.",
        );
      }
      return envelope.data;
    } catch (error) {
      if (isDevApiTrace) {
        const status = axios.isAxiosError(error)
          ? error.response?.status
          : undefined;
        console.info("[api] failed", {
          status,
          message: resolveApiErrorMessage(error),
        });
      }
      throw new Error(resolveApiErrorMessage(error));
    }
  }
}

function resolveApiErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    const envelope = error.response?.data as IApiEnvelope<unknown> | undefined;
    const fromApi = envelope?.messages?.[0]?.text;
    if (fromApi) {
      return fromApi;
    }
    if (error.message) {
      return error.message;
    }
  }
  if (error instanceof Error && error.message) {
    return error.message;
  }
  return "No se pudo completar la solicitud.";
}

export const apiAgent = new ApiAgent();
