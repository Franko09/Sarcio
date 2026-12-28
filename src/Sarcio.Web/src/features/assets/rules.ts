import type { FieldErrors } from '../../lib/api';
import { required, tooLong, withoutPasses } from '../../lib/validation';
import type { AssetValues } from './types';

/** Length limits for equipment text. Keep in step with the constants in Asset.cs and AssetTag.cs. */
export const assetLimits = {
  assetTag: 20,
  name: 100,
  /** Location, manufacturer, model and serial number. */
  detail: 100,
  notes: 2000,
} as const;

/** Letters, digits and dashes, starting with a letter or digit; checked in upper case, as stored. */
const tagPattern = /^[A-Z0-9][A-Z0-9-]*$/;

/** Checks the equipment form, adding or editing, with the same messages as the API. */
export function validateAsset(asset: AssetValues): FieldErrors {
  return withoutPasses({
    assetTag: tagProblem(asset.assetTag),
    name: required(asset.name, assetLimits.name, 'Name'),
    category: asset.category ? undefined : 'Choose a category.',
    location: tooLong(asset.location, assetLimits.detail, 'Location'),
    manufacturer: tooLong(asset.manufacturer, assetLimits.detail, 'Manufacturer'),
    model: tooLong(asset.model, assetLimits.detail, 'Model'),
    serialNumber: tooLong(asset.serialNumber, assetLimits.detail, 'Serial number'),
    notes: tooLong(asset.notes, assetLimits.notes, 'Notes'),
  });
}

function tagProblem(tag: string): string | undefined {
  const problem = required(tag, assetLimits.assetTag, 'Asset tag');
  if (problem) return problem;
  return tagPattern.test(tag.trim().toUpperCase())
    ? undefined
    : 'Asset tag can only use letters, digits and dashes, and must start with a letter or digit.';
}
