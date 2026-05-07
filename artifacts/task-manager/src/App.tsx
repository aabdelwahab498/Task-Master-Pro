import { Switch, Route, Router as WouterRouter } from "wouter";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { Toaster } from "sonner";
import { TooltipProvider } from "@/components/ui/tooltip";
import { setAuthTokenGetter, configureAxiosClient } from "@workspace/api-client-react";
import { useEffect } from "react";

import Dashboard from "@/pages/dashboard";
import Login from "@/pages/login";
import Register from "@/pages/register";
import NotFound from "@/pages/not-found";
import { PrivateRoute, PublicRoute } from "@/components/auth-guard";

// ── Auth token helpers ────────────────────────────────────────────────────────

const getAccessToken = () => localStorage.getItem("tm_token");
const getRefreshToken = () => localStorage.getItem("tm_refresh_token");

function onTokensRefreshed(accessToken: string, refreshToken: string): void {
  localStorage.setItem("tm_token", accessToken);
  localStorage.setItem("tm_refresh_token", refreshToken);
}

function onUnauthenticated(): void {
  localStorage.removeItem("tm_token");
  localStorage.removeItem("tm_refresh_token");
  localStorage.removeItem("tm_user");
  window.location.href = "/login";
}

// Configure the legacy custom-fetch client (Express backend)
setAuthTokenGetter(getAccessToken);

// Configure the Axios client (ASP.NET Core backend + token refresh)
configureAxiosClient({
  getAccessToken,
  getRefreshToken,
  onTokensRefreshed,
  onUnauthenticated,
});

// ── Query client ──────────────────────────────────────────────────────────────

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: (failureCount, error) => {
        const status = (error as { status?: number })?.status;
        if (status === 401 || status === 403 || status === 404) return false;
        return failureCount < 2;
      },
      staleTime: 30_000,
    },
  },
});

// ── Router ────────────────────────────────────────────────────────────────────

function Router() {
  return (
    <Switch>
      <Route path="/" component={() => <PublicRoute><Login /></PublicRoute>} />
      <Route path="/login" component={() => <PublicRoute><Login /></PublicRoute>} />
      <Route path="/register" component={() => <PublicRoute><Register /></PublicRoute>} />
      <Route path="/dashboard" component={() => <PrivateRoute><Dashboard /></PrivateRoute>} />
      <Route component={NotFound} />
    </Switch>
  );
}

// ── App ───────────────────────────────────────────────────────────────────────

function App() {
  useEffect(() => {
    const isDark = localStorage.getItem("tm_dark") === "true";
    if (isDark) {
      document.documentElement.classList.add("dark");
    }
  }, []);

  return (
    <QueryClientProvider client={queryClient}>
      <TooltipProvider>
        <WouterRouter base={import.meta.env.BASE_URL.replace(/\/$/, "")}>
          <Router />
        </WouterRouter>
        <Toaster position="top-right" />
      </TooltipProvider>
    </QueryClientProvider>
  );
}

export default App;
