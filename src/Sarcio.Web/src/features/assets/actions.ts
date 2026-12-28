import type { Asset } from './types';

/** What can be done to a piece of equipment from its drawer, besides editing it. */
export type AssetAction = 'retire' | 'reactivate' | 'delete';

/** How an action was applied, e.g. for a "PRS-03 retired" message. */
export type AssetChange = 'saved' | 'retired' | 'reactivated';

/**
 * The actions offered for a piece of equipment: Retire while in use, Reactivate once retired, and
 * Delete only when no request ever used it (otherwise its history would lose it).
 */
export function assetActions(asset: Pick<Asset, 'status' | 'requests'>): AssetAction[] {
  const actions: AssetAction[] = [asset.status === 'Active' ? 'retire' : 'reactivate'];
  if (asset.requests.total === 0) actions.push('delete');
  return actions;
}
