import { useCallback, useMemo } from 'react';
import { useSearchParams } from 'react-router';

/** Reads a list's filters from a query string and writes them back, leaving out the defaults. */
export interface FilterParams<F> {
  read: (params: URLSearchParams) => F;
  write: (filters: F) => URLSearchParams;
}

/** A list's filters, kept in the URL so a view can be bookmarked, shared or refreshed. */
export function useUrlFilters<F>({ read, write }: FilterParams<F>) {
  const [params, setParams] = useSearchParams();
  const filters = useMemo(() => read(params), [read, params]);

  // Replace rather than push, so typing in the search box doesn't fill the browser history.
  const changeFilters = useCallback(
    (change: Partial<F>) => setParams((current) => write({ ...read(current), ...change }), { replace: true }),
    [read, write, setParams],
  );

  const clearFilters = useCallback(() => setParams({}, { replace: true }), [setParams]);

  return { filters, changeFilters, clearFilters, isDefault: params.size === 0 };
}

/** Reads a comma-separated list. Unknown values are ignored, and the list keeps the allowed order. */
export function readList<V extends string>(
  params: URLSearchParams,
  key: string,
  allowed: readonly V[],
  fallback: V[],
): V[] {
  const value = params.get(key);
  if (value === null) return fallback;
  const listed = value.split(',');
  return allowed.filter((item) => listed.includes(item));
}

/** Whether two lists hold the same values, in any order. */
export function sameMembers(a: readonly string[], b: readonly string[]): boolean {
  return a.length === b.length && a.every((item) => b.includes(item));
}
