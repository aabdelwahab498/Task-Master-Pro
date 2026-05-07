export * from "./generated/api";
export * from "./generated/api.schemas";
export { setBaseUrl, setAuthTokenGetter } from "./custom-fetch";
export type { AuthTokenGetter } from "./custom-fetch";

export { apiClient, configureAxiosClient } from "./axios-client";
export type { AxiosClientConfig, ApiClientError } from "./axios-client";

export * from "./dotnet-api";
