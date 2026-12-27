import { getJson } from '../../lib/api';
import type { Asset } from './types';

/** Loads all the equipment from the API, sorted by asset tag. */
export function fetchAssets(signal?: AbortSignal): Promise<Asset[]> {
  return getJson<Asset[]>('/api/equipment', signal);
}

/** Loads one piece of equipment by its asset tag, e.g. "PRS-03". Fails with a 404 ApiError if there is none. */
export function fetchAsset(tag: string, signal?: AbortSignal): Promise<Asset> {
  return getJson<Asset>(`/api/equipment/${encodeURIComponent(tag)}`, signal);
}
