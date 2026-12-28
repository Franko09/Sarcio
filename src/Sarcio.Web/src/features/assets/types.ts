export const assetCategories = [
  'Press',
  'Cnc',
  'Conveyor',
  'Robot',
  'Welding',
  'Compressor',
  'Oven',
  'Packaging',
  'Facility',
  'Other',
] as const;
export type AssetCategory = (typeof assetCategories)[number];

export const assetStatuses = ['Active', 'Retired'] as const;
export type AssetStatus = (typeof assetStatuses)[number];

/** How many requests a piece of equipment has: still open, and in total. Matches the API's RequestCounts. */
export interface RequestCounts {
  open: number;
  total: number;
}

/**
 * A machine or other piece of shop equipment. People call these "equipment"; in code they are
 * assets, after the asset tag. Matches the API's AssetResponse.
 */
export interface Asset {
  /** GUID. */
  id: string;
  /** The equipment's ID on the shop floor and in URLs, upper case, e.g. "PRS-03". */
  assetTag: string;
  name: string;
  category: AssetCategory;
  /** Where it stands, e.g. "Press Shop", or null if not recorded. */
  location: string | null;
  manufacturer: string | null;
  model: string | null;
  serialNumber: string | null;
  notes: string | null;
  status: AssetStatus;
  /** ISO 8601 date and time it was retired, or null while active. */
  retiredAt: string | null;
  /** How many requests it has. */
  requests: RequestCounts;
  /** Opaque token sent back with changes, so the API can refuse a save over someone else's. */
  version: string;
}

/** What the equipment form holds, adding or editing: text as typed, and no category until one is chosen. */
export interface AssetValues {
  assetTag: string;
  name: string;
  category: AssetCategory | '';
  location: string;
  manufacturer: string;
  model: string;
  serialNumber: string;
  notes: string;
}
