import { getJson, postJson, putJson } from '../../lib/api';
import type { Asset, AssetValues } from './types';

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
export function createAsset(asset: AssetValues, signal?: AbortSignal): Promise<Asset> {
  return postJson<Asset>('/api/equipment', toBody(asset), signal);
}

/**
 * Saves corrected details (the tag never changes). Fails with a 400 ApiError holding per-field errors,
 * or a 409 with code "concurrency" when someone else saved the equipment after `version`.
 */
export function updateAsset(tag: string, asset: AssetValues, version: string, signal?: AbortSignal): Promise<Asset> {
  const { assetTag: _, ...details } = toBody(asset);
  return putJson<Asset>(`/api/equipment/${encodeURIComponent(tag)}`, { ...details, version }, signal);
}

/** The JSON the API reads: no category is null rather than an empty string. */
function toBody(asset: AssetValues) {
  return { ...asset, category: asset.category || null };
}
