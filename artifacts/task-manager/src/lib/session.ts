import type { AuthResponse } from "@workspace/api-client-react";

const KEYS = {
  token: "tm_token",
  refreshToken: "tm_refresh_token",
  user: "tm_user",
} as const;

export interface StoredUser {
  userId: number;
  username: string;
  email: string;
  role: string;
}

/**
 * Persist an auth response (access token, refresh token, user info) to localStorage.
 * Call this after login or register succeeds.
 */
export function persistSession(res: AuthResponse): void {
  localStorage.setItem(KEYS.token, res.token);
  localStorage.setItem(KEYS.refreshToken, res.refreshToken ?? "");
  localStorage.setItem(
    KEYS.user,
    JSON.stringify({
      userId: res.userId,
      username: res.username,
      email: res.email,
      role: res.role ?? "User",
    } satisfies StoredUser),
  );
}

/**
 * Update stored tokens after a silent refresh completes.
 * This is wired to the Axios client's `onTokensRefreshed` callback.
 */
export function updateStoredTokens(accessToken: string, refreshToken: string): void {
  localStorage.setItem(KEYS.token, accessToken);
  localStorage.setItem(KEYS.refreshToken, refreshToken);
}

/** Read the stored user info, or return a default if nothing is persisted. */
export function getStoredUser(): StoredUser {
  const raw = localStorage.getItem(KEYS.user);
  if (!raw) return { userId: 0, username: "User", email: "", role: "User" };
  try {
    return JSON.parse(raw) as StoredUser;
  } catch {
    return { userId: 0, username: "User", email: "", role: "User" };
  }
}

/** Clear all session data from localStorage. */
export function clearSession(): void {
  localStorage.removeItem(KEYS.token);
  localStorage.removeItem(KEYS.refreshToken);
  localStorage.removeItem(KEYS.user);
}

export function getAccessToken(): string | null {
  return localStorage.getItem(KEYS.token);
}

export function getRefreshToken(): string | null {
  return localStorage.getItem(KEYS.refreshToken);
}
