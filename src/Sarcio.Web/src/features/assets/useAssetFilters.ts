import { useUrlFilters } from '../../lib/useUrlFilters';
import { assetFilterParams } from './filterParams';

/** The equipment list filters, kept in the URL. */
export function useAssetFilters() {
  return useUrlFilters(assetFilterParams);
}
