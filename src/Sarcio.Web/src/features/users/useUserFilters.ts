import { useUrlFilters } from '../../lib/composables/useUrlFilters';
import { userFilterParams } from './filterParams';

/** The user list filters, kept in the URL. */
export function useUserFilters() {
  return useUrlFilters(userFilterParams);
}
