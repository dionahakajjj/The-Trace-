import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
} from "react";
import { api, getToken, setToken } from "./api.js";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(Boolean(getToken()));

  useEffect(() => {
    if (!getToken()) return;
    api
      .get("/api/auth/me")
      .then(setUser)
      .catch(() => setToken(null))
      .finally(() => setLoading(false));
  }, []);

  // Hyrja me dy hapa: pa kod 2FA serveri kthen requiresTwoFactor=true.
  const login = useCallback(async (email, password, totpCode) => {
    const result = await api.post("/api/auth/login", {
      email,
      password,
      totpCode: totpCode || null,
    });
    if (result.token) {
      setToken(result.token);
      setUser(result.user);
    }
    return result;
  }, []);

  const logout = useCallback(() => {
    setToken(null);
    setUser(null);
  }, []);

  const value = useMemo(
    () => ({ user, loading, login, logout }),
    [user, loading, login, logout],
  );
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth duhet përdorur brenda AuthProvider");
  return ctx;
}

export const isStaff = (user) =>
  user && (user.role === "Coordinator" || user.role === "Administrator");
