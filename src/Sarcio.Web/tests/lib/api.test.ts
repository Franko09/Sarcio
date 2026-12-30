import { afterEach, describe, expect, it, vi } from 'vitest';
import { ApiError, getJson, isUnauthorized, onUnauthorized } from '../../src/lib/api';

function answer(status: number) {
  vi.stubGlobal(
    'fetch',
    vi.fn(async () => new Response(status === 200 ? '{}' : null, { status })),
  );
}

afterEach(() => {
  vi.unstubAllGlobals();
  onUnauthorized(() => {});
});

describe('onUnauthorized', () => {
  it('should be told, and the call still fail, when the API answers 401', async () => {
    const handler = vi.fn();
    onUnauthorized(handler);
    answer(401);

    const failure = await getJson('/api/requests').catch((error: unknown) => error);

    expect(handler).toHaveBeenCalledOnce();
    expect(isUnauthorized(failure)).toBe(true);
  });

  it('should not be told when the API answers another status', async () => {
    const handler = vi.fn();
    onUnauthorized(handler);

    answer(403);
    await expect(getJson('/api/users')).rejects.toBeInstanceOf(ApiError);
    answer(200);
    await getJson('/api/users');

    expect(handler).not.toHaveBeenCalled();
  });
});

describe('isUnauthorized', () => {
  it('should be true only for a 401 answer', () => {
    expect(isUnauthorized(new ApiError(401, 'Sign in to continue.'))).toBe(true);
    expect(isUnauthorized(new ApiError(403, 'Not allowed.'))).toBe(false);
    expect(isUnauthorized(new Error('Network down.'))).toBe(false);
  });
});
