import { describe, expect, it } from 'vitest';
import { assetLabel } from '../../../src/features/assets/assetAppearance';

describe('assetLabel', () => {
  it('should give the tag then the name when both are known', () => {
    expect(assetLabel({ assetTag: 'PRS-03', name: 'Press 3' })).toBe('PRS-03 · Press 3');
  });

  it('should give only the tag when the name is unknown', () => {
    expect(assetLabel({ assetTag: 'PRS-03', name: '' })).toBe('PRS-03');
  });
});
