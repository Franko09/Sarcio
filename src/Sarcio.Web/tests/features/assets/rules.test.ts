import { describe, expect, it } from 'vitest';
import { assetLimits, validateAsset } from '../../../src/features/assets/rules';
import type { AssetValues } from '../../../src/features/assets/types';

const valid: AssetValues = {
  assetTag: 'PRS-04',
  name: 'Press 4',
  category: 'Press',
  location: '',
  manufacturer: '',
  model: '',
  serialNumber: '',
  notes: '',
};

const wrongCharacters = 'Asset tag can only use letters, digits and dashes, and must start with a letter or digit.';

describe('validateAsset', () => {
  it('should return no errors when only the required values are given', () => {
    expect(validateAsset(valid)).toEqual({});
  });

  it('should require tag, name and category when they are missing', () => {
    expect(validateAsset({ ...valid, assetTag: ' ', name: '', category: '' })).toEqual({
      assetTag: ['Asset tag is required.'],
      name: ['Name is required.'],
      category: ['Choose a category.'],
    });
  });

  it.each(['prs-04', ' PRS-04 ', '7', 'A-'])('should accept the tag when it is "%s"', (assetTag) => {
    expect(validateAsset({ ...valid, assetTag })).toEqual({});
  });

  it.each(['PRS 04', '-PRS', 'PRS_04', 'PRÉ-01'])('should refuse the tag when it is "%s"', (assetTag) => {
    expect(validateAsset({ ...valid, assetTag })).toEqual({ assetTag: [wrongCharacters] });
  });

  it('should give only the length message when the tag is too long', () => {
    expect(validateAsset({ ...valid, assetTag: 'A'.repeat(assetLimits.assetTag + 1) })).toEqual({
      assetTag: ["Asset tag can't be longer than 20 characters."],
    });
  });

  it('should refuse optional text when it is longer than the limit', () => {
    const tooLong = 'x'.repeat(assetLimits.detail + 1);
    expect(
      validateAsset({
        ...valid,
        location: tooLong,
        manufacturer: tooLong,
        model: tooLong,
        serialNumber: tooLong,
        notes: 'n'.repeat(assetLimits.notes + 1),
      }),
    ).toEqual({
      location: ["Location can't be longer than 100 characters."],
      manufacturer: ["Manufacturer can't be longer than 100 characters."],
      model: ["Model can't be longer than 100 characters."],
      serialNumber: ["Serial number can't be longer than 100 characters."],
      notes: ["Notes can't be longer than 2000 characters."],
    });
  });

  it('should accept optional text when it is exactly at the limit', () => {
    const atLimit = 'x'.repeat(assetLimits.detail);
    expect(validateAsset({ ...valid, location: atLimit, notes: 'n'.repeat(assetLimits.notes) })).toEqual({});
  });
});
