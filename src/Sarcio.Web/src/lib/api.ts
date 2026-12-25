/** A failed API call, with the HTTP status so callers can react to e.g. 404. */
export class ApiError extends Error {
  readonly status: number;

  constructor(status: number, message: string) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

/** The standard error body the API sends (RFC 9457 Problem Details). */
interface ProblemDetails {
  title?: string;
  detail?: string;
}

/** Fetches JSON from the API. Throws an ApiError with the server's explanation when it fails. */
export async function getJson<T>(url: string, signal?: AbortSignal): Promise<T> {
  const response = await fetch(url, { signal, headers: { Accept: 'application/json' } });
  if (!response.ok) {
    throw new ApiError(response.status, await describeFailure(response));
  }
  return (await response.json()) as T;
}

async function describeFailure(response: Response): Promise<string> {
  if (response.headers.get('Content-Type')?.includes('application/problem+json')) {
    const problem = (await response.json()) as ProblemDetails;
    const message = problem.detail ?? problem.title;
    if (message) return message;
  }
  return `The server answered ${response.status} ${response.statusText}.`;
}

/** True when the error is an API answer of 404 Not Found. */
export function isNotFound(error: unknown): boolean {
  return error instanceof ApiError && error.status === 404;
}
