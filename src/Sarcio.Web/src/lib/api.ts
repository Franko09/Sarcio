/** Error messages for each field, keyed by the API's JSON property name, e.g. { title: ['Title is required.'] }. */
export type FieldErrors = Partial<Record<string, string[]>>;

/** A failed API call: the HTTP status, the server's problem code if any, and any per-field errors. */
export class ApiError extends Error {
  readonly status: number;
  /** A stable code for the problem, e.g. "concurrency" when someone else saved first. */
  readonly code: string | undefined;
  readonly fieldErrors: FieldErrors;

  constructor(
    status: number,
    message: string,
    { code, fieldErrors = {} }: { code?: string; fieldErrors?: FieldErrors } = {},
  ) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.code = code;
    this.fieldErrors = fieldErrors;
  }
}

/** The standard error body the API sends (RFC 9457 Problem Details); validation errors add `errors`. */
interface ProblemDetails {
  title?: string;
  detail?: string;
  code?: string;
  errors?: FieldErrors;
}

let unauthorizedHandler: (() => void) | undefined;

/**
 * Sets what happens when the API answers 401 Unauthorized, meaning nobody is signed in any more, e.g.
 * their session expired or their access was removed. The call still fails with an ApiError.
 */
export function onUnauthorized(handler: () => void) {
  unauthorizedHandler = handler;
}

/** Fetches JSON from the API. Throws an ApiError with the server's explanation when it fails. */
export function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
  return send<T>(url, { signal });
}

/** Sends a JSON body with POST and returns the JSON answer. Throws an ApiError when it fails. */
export function postJson<T>(url: string, body: unknown, signal?: AbortSignal): Promise<T> {
  return sendJson<T>('POST', url, body, signal);
}

/** Sends a JSON body with PUT and returns the JSON answer. Throws an ApiError when it fails. */
export function putJson<T>(url: string, body: unknown, signal?: AbortSignal): Promise<T> {
  return sendJson<T>('PUT', url, body, signal);
}

/** Sends a JSON body with DELETE. Expects no content back. Throws an ApiError when it fails. */
export function deleteJson(url: string, body: unknown, signal?: AbortSignal): Promise<void> {
  return sendJson<void>('DELETE', url, body, signal);
}

function sendJson<T>(method: string, url: string, body: unknown, signal?: AbortSignal): Promise<T> {
  return send<T>(url, {
    method,
    body: JSON.stringify(body),
    headers: { 'Content-Type': 'application/json' },
    signal,
  });
}

async function send<T>(url: string, init: RequestInit): Promise<T> {
  const response = await fetch(url, {
    ...init,
    headers: { Accept: 'application/json', ...init.headers },
  });
  if (response.status === 401) unauthorizedHandler?.();
  if (!response.ok) throw await toApiError(response);
  // 204 No Content, e.g. after a delete, has no body to read.
  if (response.status === 204) return undefined as T;
  return (await response.json()) as T;
}

async function toApiError(response: Response): Promise<ApiError> {
  const fallback = `The server answered ${response.status} ${response.statusText}.`;
  if (!response.headers.get('Content-Type')?.includes('application/problem+json')) {
    return new ApiError(response.status, fallback);
  }

  const problem = (await response.json()) as ProblemDetails;
  return new ApiError(response.status, problem.detail ?? problem.title ?? fallback, {
    code: problem.code,
    fieldErrors: problem.errors,
  });
}

/** True when the error is an API answer of 401 Unauthorized: nobody is signed in. */
export function isUnauthorized(error: unknown): boolean {
  return error instanceof ApiError && error.status === 401;
}

/** True when the error is an API answer of 404 Not Found. */
export function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404;
}

/** True when the API refused a save because someone else saved the same thing first. */
export function isConcurrencyConflict(error: unknown): boolean {
  return error instanceof ApiError && error.code === 'concurrency';
}
