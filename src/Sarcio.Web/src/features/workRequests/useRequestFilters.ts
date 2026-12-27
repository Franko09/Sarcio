import { useCallback, useMemo } from 'react';
import { useSearchParams } from 'react-router';
import { filtersFromParams, filtersToParams } from './filterParams';
import type { RequestFilters } from './filters';

/** The request list filters, kept in the URL so a view can be bookmarked, shared or refreshed. */
export function useRequestFilters() {
  const [params, setParams] = useSearchParams();
  const filters = useMemo(() => filtersFromParams(params), [params]);

  // Replace rather than push, so typing in the search box doesn't fill the browser history.
  const changeFilters = useCallback(
    (change: Partial<RequestFilters>) =>
      setParams((current) => filtersToParams({ ...filtersFromParams(current), ...change }), {
        replace: true,
      }),
    [setParams],
  );

  const clearFilters = useCallback(() => setParams({}, { replace: true }), [setParams]);

  return { filters, changeFilters, clearFilters, isDefault: params.size === 0 };
}
