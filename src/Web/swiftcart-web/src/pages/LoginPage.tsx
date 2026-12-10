import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { UseAuth } from "../auth/AuthContext";
import { loginRequest } from "../api/auth";

export default function LoginPage()
{
    const [email,setEmail] = useState('');
    const [password,setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const { login } = UseAuth();
    const navigate = useNavigate();

    const handleSubmit: React.ComponentProps<'form'>['onSubmit'] = async (e) => {
        e.preventDefault();
        setError(null);

        try {
            const result = await loginRequest(email, password);
            login(result.accessToken);
            navigate('/me');
        } catch (error) {
            setError(error instanceof Error ? error.message : 'Login Failed');
        }
    };

    return (
        <form onSubmit={handleSubmit}>
            <h2>Login</h2>

            <div>
                <label htmlFor="email">Email</label>
                <input
                    id="email"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                />
            </div>
            <div>
                <label htmlFor="password">Password</label>
                <input
                    id="password"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                />
            </div>

            {error && <p style={{color:'red'}}>{error}</p>}

            <button type="submit">Login</button>
        </form>
    );
}