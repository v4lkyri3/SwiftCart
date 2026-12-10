const baseUrl = import.meta.env.VITE_API_URL;

export async function postJson<TResponse>(path:string,body:unknown) :Promise<TResponse>
{
    const response = await fetch(`${baseUrl}${path}`,
        {
            method:'POST',
            headers:{'content-type': 'application/json'},
            body: JSON.stringify(body),
        }
    );

    if(!response.ok)
    {
        const error = await response.json().catch(() => null);
        throw new Error (error?.error?? `Request Failed (${response.status})`);
    }

    return response.json();

}

export async function getJson<TResponse>(path:string,token:string) : Promise<TResponse>
{
    const response = await fetch(`${baseUrl}${path}`,{
        headers: { Authorization: `Bearer ${token}`}
    });

    if(!response.ok)
        throw new Error(`Request failed (${response.status})`);
    return response.json();
}