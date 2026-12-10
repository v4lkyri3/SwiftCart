import { useState } from "react";
import { postJson } from "../api/client";

export default function RegisterPage()
{

    const [fullName,setFullName] = useState('');
    const [email,setEmail] = useState('');
    const [password,setPassword] = useState('');

    const handleSubmit : React.ComponentProps<'form'>['onSubmit']= async (e) => {
        e.preventDefault();
        try {
            const result = await postJson('/api/users/register',{fullName,email,password});
            console.log('User Registered!',result);
        } catch (error) {
            console.log(error);
        }
        console.log({ fullName,email,password});
    };

    return (
        <form onSubmit={handleSubmit}>
            <h2>Register</h2>
            <div>
                <label htmlFor="fullName">Full name</label>
                <input
                    id="fullName"
                    value={fullName}
                    onChange={(e) => setFullName(e.target.value)}
                />
            </div>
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
            <button type="submit">Register</button>
        </form>
    );

}