import { Redirect } from "wouter";

export function PrivateRoute({ children }: { children: React.ReactNode }) {
  const token = localStorage.getItem("tm_token");
  if (!token) {
    return <Redirect to="/login" replace />;
  }
  return <>{children}</>;
}

export function PublicRoute({ children }: { children: React.ReactNode }) {
  const token = localStorage.getItem("tm_token");
  if (token) {
    return <Redirect to="/dashboard" replace />;
  }
  return <>{children}</>;
}
