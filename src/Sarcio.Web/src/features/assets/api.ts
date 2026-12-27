import { getJson } from '../../lib/api';
import type { Asset } from './types';

/** Loads all the equipment from the API, sorted by asset tag. */
export function fetchAssets(signal?: AbortSignal): Promise<Asset[]> {
  return getJson<Asset[]>('/api/equipment', signal);
}
