/* eslint-disable no-return-assign */
import { type ApiResponse as AR } from './api'

export type ApiResponse<TRespose> = AR & {
    data?: TRespose
}


type HttpRequestOptions = {
    body?: Record<string, any> ,
    headers?: Record<string, string> ,
    signal?: AbortSignal | null ,
    cache?: RequestCache 
}

export async function GetAsync<TRespose>(
    url: string,
    requestOptions: HttpRequestOptions 
) {
   const {
       body = {},
       headers = {},
       signal = null,
       cache = 'default'
   } = requestOptions
    let params = '?'
    Object.keys(body).forEach(key => params = body[key] ? `${params}${key}=${body[key]}&` : '')
    const httpResponse = await fetch(`${url}${params}`, {
        method: 'GET',
        headers,
        cache,
        signal
    })

    const response: ApiResponse<TRespose> = httpResponse.headers.get('content-type')?.includes('application/json')
        ? await httpResponse.json()
        : {} satisfies ApiResponse<TRespose>

    return { ...response, ok: httpResponse.ok }
}

export async function PostAsync<TRespose>(
    url: string,
    body: object = {},
    signal?: AbortSignal,
    cache: RequestCache = 'default'
) {
    const request = await fetch(url, {
        method: 'POST',
        cache,
        body: JSON.stringify(body ?? {}),
        headers: {
            'Content-Type': 'application/json'
        },
        signal
    })
    const { headers, ok } = request
    const response: ApiResponse<TRespose> = headers.get('content-type')?.includes('json')
        ? await request.json()
        : {} satisfies ApiResponse<TRespose>

    return { ...response, ok }
}

export async function PutAsync<TRespose>(
    url: string,
    body: object = {},
    signal?: AbortSignal,
    cache: RequestCache = 'default'
) {
    const request = await fetch(url, {
        method: 'PUT',
        cache,
        body: JSON.stringify(body ?? {}),
        headers: {
            'Content-Type': 'application/json'
        },
        signal
    })
    const { headers, ok } = request

    const response: ApiResponse<TRespose> = headers.get('content-type')?.includes('application/json')
        ? await request.json()
        : {} satisfies ApiResponse<TRespose>

    return { ...response, ok }
}

export async function DeleteAsync<TRespose>(
    url: string,
    body: object = {},
    signal?: AbortSignal,
    cache: RequestCache = 'default'
) {
    const request = await fetch(url, {
        method: 'DELETE',
        cache,
        body: JSON.stringify(body ?? {}),
        signal,
        headers: {
            'Content-Type': 'application/json'
        }
    })
    const { headers, ok } = request

    const response: ApiResponse<TRespose> = headers.get('content-type')?.includes('application/json')
        ? await request.json()
        : {} satisfies ApiResponse<TRespose>

    return { ...response, ok }
}