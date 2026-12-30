import { describe, expect, it } from 'vitest';
import { effectScope, nextTick, ref } from 'vue';
import { useAsync } from '../../../src/lib/composables/useAsync';

/** A load whose answers the test settles by hand, recording each call's argument and signal. */
function controlledLoad<T>() {
  const calls: { arg: unknown; signal: AbortSignal; resolve: (value: T) => void; reject: (error: unknown) => void }[] =
    [];
  const load = (arg: unknown) => (signal: AbortSignal) =>
    new Promise<T>((resolve, reject) => calls.push({ arg, signal, resolve, reject }));
  return { calls, load };
}

const settle = () => new Promise((resolve) => setTimeout(resolve));

describe('useAsync', () => {
  it('should show the data when the load succeeds', async () => {
    const { calls, load } = controlledLoad<string>();
    const { state } = useAsync(load('a'));

    expect(state.value.status).toBe('loading');
    calls[0].resolve('data');
    await settle();
    expect(state.value).toEqual({ status: 'loaded', data: 'data' });
  });

  it('should show the error and start over on retry when the load fails', async () => {
    const { calls, load } = controlledLoad<string>();
    const { state, retry } = useAsync(load('a'));

    calls[0].reject(new Error('Server down.'));
    await settle();
    expect(state.value).toEqual({ status: 'failed', error: new Error('Server down.') });

    retry();
    expect(state.value.status).toBe('loading');
    calls[1].resolve('data');
    await settle();
    expect(state.value).toEqual({ status: 'loaded', data: 'data' });
  });

  it('should keep showing the data while it reloads', async () => {
    const { calls, load } = controlledLoad<string>();
    const { state, reload } = useAsync(load('a'));
    calls[0].resolve('old');
    await settle();

    reload();
    expect(state.value).toEqual({ status: 'loaded', data: 'old' });
    calls[1].resolve('new');
    await settle();
    expect(state.value).toEqual({ status: 'loaded', data: 'new' });
  });

  it('should load again and ignore the stale answer when the source changes', async () => {
    const { calls, load } = controlledLoad<string>();
    const number = ref('WR-1');
    const scope = effectScope();
    const { state } = scope.run(() => useAsync((signal) => load(number.value)(signal), number))!;

    number.value = 'WR-2';
    await nextTick();
    expect(calls.map((call) => call.arg)).toEqual(['WR-1', 'WR-2']);
    expect(calls[0].signal.aborted).toBe(true);

    // The old load answers last, and must not replace the newer data.
    calls[1].resolve('fresh');
    await settle();
    calls[0].resolve('stale');
    await settle();
    expect(state.value).toEqual({ status: 'loaded', data: 'fresh' });
    scope.stop();
    expect(calls[1].signal.aborted).toBe(true);
  });

  it('should show the given data when set from elsewhere', () => {
    const { load } = controlledLoad<string>();
    const { state, setData } = useAsync(load('a'));

    setData('saved');
    expect(state.value).toEqual({ status: 'loaded', data: 'saved' });
  });
});
