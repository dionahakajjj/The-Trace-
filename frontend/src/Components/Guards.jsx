import { Navigate } from "react-router-dom";
import { useAuth } from "../auth.jsx";

/** Lejon vetëm rolet e dhëna. Kontrolli i vërtetë bëhet gjithmonë në backend; ky është vetëm për përdorshmëri. */
export default function RequireRole({ roles, children }) {
  const { user, loading } = useAuth();
  if (loading) return <p className="muted">Duke ngarkuar…</p>;
  if (!user) return <Navigate to="/hyr" replace />;
  if (!roles.includes(user.role)) return <Navigate to="/" replace />;
  return children;
}
