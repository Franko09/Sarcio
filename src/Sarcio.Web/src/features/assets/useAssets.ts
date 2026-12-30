import { toValue } from 'vue';
import type { MaybeRefOrGetter } from 'vue';
import { useAsync } from '../../lib/composables/useAsync';
import { fetchAssets, fetchAsset } from './api';

/** Loads all the equipment, with a way to try again after a failure. */
export function useAssets() {
  return useAsync(fetchAssets);
}

/** Loads one piece of equipment by its asset tag, again whenever it changes. */
export function useAsset(tag: MaybeRefOrGetter<string>) {
  return useAsync(
    (signal) => fetchAsset(toValue(tag), signal),
    () => toValue(tag),
  );
}
