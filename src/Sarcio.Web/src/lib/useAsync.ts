import { useCallback, useEffect, useState } from 'react';

export type AsyncState<T> =
  | { status: 'loading' }
  | { status: 'loaded'; data: T }
  | { status: 'failed'; error: Error };

const loading = { status: 'loading' } as const;

/**
 * Runs an async load and tracks its state. `retry` starts over after a failure; `reload` fetches
 * fresh data while still showing what is already loaded; `setData` shows data obtained elsewhere,
 * such as what the API answered after a save.
 * The load runs again whenever the function changes, so wrap it in useCallback
 * with the values it depends on. A load still running is aborted when replaced.
 */
export function useAsync<T>(load: (signal: AbortSignal) => Promise<T>) {
  const [attempt, setAttempt] = useState(0);
  const [keepShowing, setKeepShowing] = useState(false);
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

  const current = result?.load === load ? result : undefined;
  const state: AsyncState<T> =
    current && (current.attempt === attempt || (keepShowing && current.state.status === 'loaded'))
      ? current.state
      : loading;

  const retry = useCallback(() => {
    setKeepShowing(false);
    setAttempt((n) => n + 1);
  }, []);
  const reload = useCallback(() => {
    setKeepShowing(true);
    setAttempt((n) => n + 1);
  }, []);

  const setData = useCallback(
    (data: T) => setResult({ load, attempt, state: { status: 'loaded', data } }),
    [load, attempt],
  );

  return { state, retry, reload, setData };
}
