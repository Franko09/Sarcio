import { useUrlFilters } from '../../lib/composables/useUrlFilters';
import { requestFilterParams } from './filterParams';

/** The request list filters, kept in the URL. */
export function useRequestFilters() {
  return useUrlFilters(requestFilterParams);
}
