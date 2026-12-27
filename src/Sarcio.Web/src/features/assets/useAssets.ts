import { useCallback } from 'react';
import { useAsync } from '../../lib/useAsync';
import { fetchAsset, fetchAssets } from './api';

/** Loads all the equipment, with a way to try again after a failure. */
export function useAssets() {
  return useAsync(fetchAssets);
}

/** Loads one piece of equipment by its asset tag, again whenever the tag changes. */
export function useAsset(tag: string) {
  return useAsync(useCallback((signal: AbortSignal) => fetchAsset(tag, signal), [tag]));
}
