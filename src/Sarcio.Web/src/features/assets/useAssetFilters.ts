import { useUrlFilters } from '../../lib/composables/useUrlFilters';
import { assetFilterParams } from './filterParams';

/** The equipment list filters, kept in the URL. */
export function useAssetFilters() {
  return useUrlFilters(assetFilterParams);
}
