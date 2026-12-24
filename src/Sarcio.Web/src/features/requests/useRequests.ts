import { useEffect, useState } from 'react';
import { fetchRequests } from './api';
import type { WorkRequest } from './types';

type RequestsState =
  | { status: 'loading' }
  | { status: 'loaded'; requests: WorkRequest[] }
  | { status: 'failed'; error: string };

/** Loads the work requests, with a way to try again after a failure. */
export function useRequests() {
  const [state, setState] = useState<RequestsState>({ status: 'loading' });
  const [attempt, setAttempt] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    fetchRequests(controller.signal)
      .then((requests) => setState({ status: 'loaded', requests }))
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setState({
          status: 'failed',
          error: error instanceof Error ? error.message : 'Unknown error.',
        });
      });

    return () => controller.abort();
  }, [attempt]);

  const retry = () => {
    setState({ status: 'loading' });
    setAttempt((n) => n + 1);
  };

  return { state, retry };
}
