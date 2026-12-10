import type { ReactNode } from "react";
import { UseAuth } from "./AuthContext";
import { Navigate } from "react-router-dom";

export default function ProtectedRoute({children}: {children:ReactNode}) {
    const {token} = UseAuth();
    if(!token)
        return <Navigate to="/login" replace/>;

    return <>{children}</>;
}