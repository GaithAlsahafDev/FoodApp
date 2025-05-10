import { createContext, useContext, useEffect, useState, ReactNode } from "react";
import userManager from "../auth/auth-service";

type AuthContextType = {
  userName: string | null;
  role: string | null;
  isAuthenticated: boolean;
};

const AuthContext = createContext<AuthContextType>({
  userName: null,
  role: null,
  isAuthenticated: false,
});

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [userName, setUserName] = useState<string | null>(null);
  const [role, setRole] = useState<string | null>(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);

  useEffect(() => {
    userManager.getUser().then((user) => {
      if (user && !user.expired) {
        const extractedName =
          user.profile.name
            ? String(user.profile.name)
            : user.profile.preferred_username
            ? String(user.profile.preferred_username)
            : null;

        const extractedRole =
          user.profile.role
            ? String(user.profile.role)
            : user.profile.UserRoleType
            ? String(user.profile.UserRoleType)
            : null;

        setUserName(extractedName);
        setRole(extractedRole);
        setIsAuthenticated(true);
      }
    });
  }, []);

  return (
    <AuthContext.Provider value={{ userName, role, isAuthenticated }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => useContext(AuthContext);
