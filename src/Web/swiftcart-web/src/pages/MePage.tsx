import { useEffect, useState } from "react";
import { UseAuth } from "../auth/AuthContext";
import { getJson } from "../api/client";

type Me = { 
    id : string;
    email : string
};

export default function MePage()
{
    const {token} = UseAuth();
    const [me,setMe] = useState<Me | null>(null);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if(!token) return;
        getJson<Me>('/api/users/me', token)
            .then(setMe)
            .catch((error) => setError(error.message));
    }, [token]);

    if(!token)  return <p>Please log in.</p>;
    if(error)   return <p style={{color:'red'}}>{error}</p>;
    if(!me) return <p>Loading...</p>;

    return (
        <div>
            <h2>My Profile</h2>
            <p>Id:{me.id}</p>
            <p>Email: {me.email}</p>
        </div>
    );
}