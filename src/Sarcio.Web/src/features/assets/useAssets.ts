import { useAsync } from '../../lib/useAsync';
import { fetchAssets } from './api';

/** Loads all the equipment, with a way to try again after a failure. */
export function useAssets() {
  return useAsync(fetchAssets);
}
