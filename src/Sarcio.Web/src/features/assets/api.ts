import { getJson, postJson } from '../../lib/api';
import type { Asset, NewAsset } from './types';

/** Loads all the equipment from the API, sorted by asset tag. */
export function fetchAssets(signal?: AbortSignal): Promise<Asset[]> {
  return getJson<Asset[]>('/api/equipment', signal);
}

/** Loads one piece of equipment by its asset tag, e.g. "PRS-03". Fails with a 404 ApiError if there is none. */
export function fetchAsset(tag: string, signal?: AbortSignal): Promise<Asset> {
  return getJson<Asset>(`/api/equipment/${encodeURIComponent(tag)}`, signal);
}

/**
 * Adds a piece of equipment and returns it as saved. Fails with a 400 ApiError holding per-field
 * errors, e.g. when the tag is already used.
 */
export function registerAsset(asset: NewAsset, signal?: AbortSignal): Promise<Asset> {
  return postJson<Asset>('/api/equipment', { ...asset, category: asset.category || null }, signal);
}
