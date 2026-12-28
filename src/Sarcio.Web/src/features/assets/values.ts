import type { Asset, AssetValues } from './types';

/** The equipment form when adding: everything blank, no category chosen. */
export const emptyAssetValues: AssetValues = {
  assetTag: '',
  name: '',
  category: '',
  location: '',
  manufacturer: '',
  model: '',
  serialNumber: '',
  notes: '',
};

/** The equipment form when editing: the saved values, with blank text for what isn't recorded. */
export function valuesOf(asset: Asset): AssetValues {
  return {
    assetTag: asset.assetTag,
    name: asset.name,
    category: asset.category,
    location: asset.location ?? '',
    manufacturer: asset.manufacturer ?? '',
    model: asset.model ?? '',
    serialNumber: asset.serialNumber ?? '',
    notes: asset.notes ?? '',
  };
}
