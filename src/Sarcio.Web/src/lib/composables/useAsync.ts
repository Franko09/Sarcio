import { onScopeDispose, shallowRef, watch } from 'vue';
import type { WatchSource } from 'vue';

export type AsyncState<T> = { status: 'loading' } | { status: 'loaded'; data: T } | { status: 'failed'; error: Error };

const loading = { status: 'loading' } as const;

/**
 * Runs an async load and tracks its state. `retry` starts over after a failure; `reload` fetches
 * fresh data while still showing what is already loaded; `setData` shows data obtained elsewhere,
 * such as what the API answered after a save.
 *
 * @param load Fetches the data; it is given a signal that aborts when the load is replaced.
 * @param source What the load depends on, e.g. a getter for a request number: it runs again when
 *   that changes, and a load still running is aborted.
 */
export function useAsync<T>(load: (signal: AbortSignal) => Promise<T>, source?: WatchSource) {
  const state = shallowRef<AsyncState<T>>(loading);
  let running: AbortController | undefined;

  function run(keepShowing: boolean) {
    running?.abort();
    const controller = new AbortController();
    running = controller;
    if (!(keepShowing && state.value.status === 'loaded')) state.value = loading;

    load(controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) state.value = { status: 'loaded', data };
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        state.value = { status: 'failed', error: error instanceof Error ? error : new Error('Unknown error.') };
      });
  }

  if (source) watch(source, () => run(false), { immediate: true });
  else run(false);
  onScopeDispose(() => running?.abort());

  return {
    state,
    retry: () => run(false),
    reload: () => run(true),
    setData: (data: T) => {
      state.value = { status: 'loaded', data };
    },
  };
}
