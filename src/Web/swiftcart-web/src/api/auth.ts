import { postJson } from "./client";

export type LoginResponse = {
    accessToken : string;
    tokenType : string;
};

export function loginRequest(email:string,password:string)
{
    return postJson<LoginResponse>('/api/users/login',{email,password});
}