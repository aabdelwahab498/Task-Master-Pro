import axios from "axios";
import type { AxiosInstance, AxiosError, InternalAxiosRequestConfig } from "axios";

// ── Types ────────────────────────────────────────────────────────────────────

export interface AxiosClientConfig {
  baseUrl?: string | null;
  getAccessToken?: () => string | null;
  getRefreshToken?: () => string | null;
  onTokensRefreshed?: (accessToken: string, refreshToken: string) => void;
  onUnauthenticated?: () => void;
}

export interface RefreshedTokens {
  token: string;
  refreshToken: string;
  expiresAt: string;
  refreshTokenExpiresAt: string;
}

// ── Module-level configuration ────────────────────────────────────────────────

let _baseUrl: string | null = null;
let _getAccessToken: (() => string | null) | null = null;
let _getRefreshToken: (() => string | null) | null = null;
let _onTokensRefreshed: ((accessToken: string, refreshToken: string) => void) | null = null;
let _onUnauthenticated: (() => void) | null = null;

/**
 * Configure the shared Axios API client.
 * Call this once on app startup (e.g. in App.tsx) before any API calls are made.
 */
export function configureAxiosClient(config: AxiosClientConfig): void {
  if ("baseUrl" in config) _baseUrl = config.baseUrl ?? null;
  if (config.getAccessToken) _getAccessToken = config.getAccessToken;
  if (config.getRefreshToken) _getRefreshToken = config.getRefreshToken;
  if (config.onTokensRefreshed) _onTokensRefreshed = config.onTokensRefreshed;
  if (config.onUnauthenticated) _onUnauthenticated = config.onUnauthenticated;
}

// ── Axios instance ─────────────────────────────────────────────────────────────

export const apiClient: AxiosInstance = axios.create({
  headers: {
    "Content-Type": "application/json",
    Accept: "application/json",
  },
});

// ── Request interceptor: inject base URL + Bearer token ───────────────────────

apiClient.interceptors.request.use((config) => {
  if (_baseUrl && config.url?.startsWith("/")) {
    config.baseURL = _baseUrl;
  }

  const token = _getAccessToken?.();
  if (token && !config.headers["Authorization"]) {
    config.headers["Authorization"] = `Bearer ${token}`;
  }

  return config;
});

// ── Response interceptor: 401 → refresh → retry ────────────────────────────────

let _isRefreshing = false;
let _failedQueue: Array<{
  resolve: (token: string) => void;
  reject: (err: unknown) => void;
}> = [];

function processQueue(error: unknown, token: string | null): void {
  _failedQueue.forEach(({ resolve, reject }) => {
    if (error) reject(error);
    else resolve(token!);
  });
  _failedQueue = [];
}

type RetryableConfig = InternalAxiosRequestConfig & { _retry?: boolean };

apiClient.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const original = error.config as RetryableConfig | undefined;

    if (
      error.response?.status === 401 &&
      original &&
      !original._retry &&
      !original.url?.includes("/auth/refresh")
    ) {
      if (_isRefreshing) {
        return new Promise<string>((resolve, reject) => {
          _failedQueue.push({ resolve, reject });
        })
          .then((token) => {
            original.headers["Authorization"] = `Bearer ${token}`;
            return apiClient(original);
          })
          .catch((err) => Promise.reject(err));
      }

      original._retry = true;
      _isRefreshing = true;

      const refreshToken = _getRefreshToken?.();

      if (!refreshToken) {
        _isRefreshing = false;
        processQueue(error, null);
        _onUnauthenticated?.();
        return Promise.reject(normalizeError(error));
      }

      try {
        const baseUrl = _baseUrl ?? "";
        const { data } = await axios.post<RefreshedTokens>(
          `${baseUrl}/api/auth/refresh`,
          { refreshToken },
          { headers: { "Content-Type": "application/json" } },
        );

        _onTokensRefreshed?.(data.token, data.refreshToken);
        processQueue(null, data.token);
        original.headers["Authorization"] = `Bearer ${data.token}`;
        return apiClient(original);
      } catch (refreshError) {
        processQueue(refreshError, null);
        _onUnauthenticated?.();
        return Promise.reject(refreshError);
      } finally {
        _isRefreshing = false;
      }
    }

    return Promise.reject(normalizeError(error));
  },
);

// ── Error normalisation ────────────────────────────────────────────────────────

export interface ApiClientError extends Error {
  status: number;
  data: unknown;
}

function normalizeError(error: AxiosError): ApiClientError | unknown {
  if (!axios.isAxiosError(error) || !error.response) return error;

  const data = error.response.data as Record<string, unknown> | undefined;
  const msg =
    (typeof data?.message === "string" ? data.message : null) ??
    (typeof data?.title === "string" ? data.title : null) ??
    `HTTP ${error.response.status} ${error.response.statusText}`;

  const normalized = new Error(msg) as ApiClientError;
  normalized.status = error.response.status;
  normalized.data = data;
  return normalized;
}
