import { useCallback, useEffect, useState } from 'react';

export type AsyncState<T> =
  | { status: 'loading' }
  | { status: 'loaded'; data: T }
  | { status: 'failed'; error: Error };

const loading = { status: 'loading' } as const;

/**
 * Runs an async load and tracks its state, with a way to try again after a failure.
 * The load runs again whenever the function changes, so wrap it in useCallback
 * with the values it depends on. A load still running is aborted when replaced.
 */
export function useAsync<T>(load: (signal: AbortSignal) => Promise<T>) {
  const [attempt, setAttempt] = useState(0);
  // Each result remembers which load and attempt produced it; any other result is stale.
  const [result, setResult] = useState<{
    load: typeof load;
    attempt: number;
    state: AsyncState<T>;
  }>();

  useEffect(() => {
    const controller = new AbortController();
    const settle = (state: AsyncState<T>) => setResult({ load, attempt, state });

    load(controller.signal)
      .then((data) => settle({ status: 'loaded', data }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        settle({
          status: 'failed',
          error: error instanceof Error ? error : new Error('Unknown error.'),
        });
      });

    return () => controller.abort();
  }, [load, attempt]);

  const state: AsyncState<T> =
    result && result.load === load && result.attempt === attempt ? result.state : loading;
  const retry = useCallback(() => setAttempt((n) => n + 1), []);

  return { state, retry };
}
