import { createContext, useContext, useState, type ReactNode } from "react";

type AuthContextValue = {
    token : string | null;
    login: (token :string) => void;
    logout: () => void;
};

const AuthContext = createContext<AuthContextValue | null> (null);

export function AuthProvider({children}:{children:ReactNode})
{
    const [token,setToken] = useState<string | null>(
        () => localStorage.getItem('token')
    );

    const value: AuthContextValue = {
        token,
        login : (newToken) => {
            localStorage.setItem('token',newToken);
            setToken(newToken);
        },
        logout : () => {
            localStorage.removeItem('token');
            setToken(null);
        }
    };

    return <AuthContext.Provider value = {value}>{children}</AuthContext.Provider>;
}

export function UseAuth()
{
    const context = useContext(AuthContext);
    if(!context)
        throw new Error('useAuth must be used inside AuthProvider');
    return context;
}