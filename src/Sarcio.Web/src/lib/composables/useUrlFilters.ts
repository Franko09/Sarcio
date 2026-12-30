import { computed } from 'vue';
import type { LocationQuery } from 'vue-router';
import { useRoute, useRouter } from 'vue-router';

/** Reads a list's filters from a query string and writes them back, leaving out the defaults. */
export interface FilterParams<F> {
  read: (params: URLSearchParams) => F;
  write: (filters: F) => URLSearchParams;
}

/** A list's filters, kept in the URL so a view can be bookmarked, shared or refreshed. */
export function useUrlFilters<F>({ read, write }: FilterParams<F>) {
  const route = useRoute();
  const router = useRouter();
  const params = computed(() => toSearchParams(route.query));

  return {
    filters: computed(() => read(params.value)),
    // Replace rather than push, so typing in the search box doesn't fill the browser history.
    changeFilters: (change: Partial<F>) =>
      router.replace({ query: toQuery(write({ ...read(params.value), ...change })) }),
    clearFilters: () => router.replace({ query: {} }),
    isDefault: computed(() => params.value.size === 0),
  };
}

/** The router's query as URLSearchParams; a key given twice keeps its first value. */
export function toSearchParams(query: LocationQuery): URLSearchParams {
  const params = new URLSearchParams();
  for (const [key, value] of Object.entries(query)) {
    const first = Array.isArray(value) ? value[0] : value;
    if (first !== null && first !== undefined) params.set(key, first);
  }
  return params;
}

/** URLSearchParams as a query the router can navigate to. */
export function toQuery(params: URLSearchParams): Record<string, string> {
  return Object.fromEntries(params);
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
