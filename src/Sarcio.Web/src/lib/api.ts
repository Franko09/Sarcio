/** Error messages for each field, keyed by the API's JSON property name, e.g. { title: ['Title is required.'] }. */
export type FieldErrors = Partial<Record<string, string[]>>;

/** A failed API call, with the HTTP status so callers can react to e.g. 404, and any per-field errors. */
export class ApiError extends Error {
  readonly status: number;
  readonly fieldErrors: FieldErrors;

  constructor(status: number, message: string, fieldErrors: FieldErrors = {}) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.fieldErrors = fieldErrors;
  }
}

/** The standard error body the API sends (RFC 9457 Problem Details); validation errors add `errors`. */
interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: FieldErrors;
}

/** Fetches JSON from the API. Throws an ApiError with the server's explanation when it fails. */
export function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
  return send<T>(url, { signal });
}

/** Sends a JSON body with POST and returns the JSON answer. Throws an ApiError when it fails. */
export function postJson<T>(url: string, body: unknown, signal?: AbortSignal): Promise<T> {
  return send<T>(url, {
    method: 'POST',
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
  if (!response.ok) throw await toApiError(response);
  return (await response.json()) as T;
}

async function toApiError(response: Response): Promise<ApiError> {
  const fallback = `The server answered ${response.status} ${response.statusText}.`;
  if (!response.headers.get('Content-Type')?.includes('application/problem+json')) {
    return new ApiError(response.status, fallback);
  }

  const problem = (await response.json()) as ProblemDetails;
  return new ApiError(response.status, problem.detail ?? problem.title ?? fallback, problem.errors);
}

/** True when the error is an API answer of 404 Not Found. */
export function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404;
}
