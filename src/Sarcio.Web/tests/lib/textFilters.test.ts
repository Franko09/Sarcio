import { describe, expect, it } from 'vitest';
import {
  distinctTexts,
  matchesTexts,
  readTexts,
  textChoices,
  textsPicked,
  writeTexts,
} from '../../src/lib/textFilters';

describe('distinctTexts', () => {
  it('should list each recorded text once, alphabetically, when items share or lack one', () => {
    const items = [{ text: 'Press Shop' }, { text: 'Assembly' }, { text: null }, { text: 'Press Shop' }];
    expect(distinctTexts(items, (item) => item.text)).toEqual(['Assembly', 'Press Shop']);
  });
});

describe('textChoices', () => {
  it('should offer the recorded texts when the filter is off', () => {
    expect(textChoices(['Assembly', 'Machining'], null)).toEqual(['Assembly', 'Machining']);
  });

  it('should add picked texts at the end when no record has them', () => {
    expect(textChoices(['Assembly', 'Machining'], ['Machining', 'Mezzanine'])).toEqual([
      'Assembly',
      'Machining',
      'Mezzanine',
    ]);
  });
});

describe('matchesTexts', () => {
  it('should pass every record, including those with none, when the filter is off', () => {
    expect(matchesTexts(null, 'Assembly')).toBe(true);
    expect(matchesTexts(null, null)).toBe(true);
  });

  it('should pass only picked texts when the filter is on', () => {
    expect(matchesTexts(['Assembly'], 'Assembly')).toBe(true);
    expect(matchesTexts(['Assembly'], 'Machining')).toBe(false);
    expect(matchesTexts(['Assembly'], null)).toBe(false);
  });
});

describe('textsPicked', () => {
  it('should turn the filter off when every recorded text is ticked', () => {
    expect(textsPicked(['Machining', 'Assembly'], ['Assembly', 'Machining'])).toBeNull();
  });

  it('should keep the ticked texts when some are unticked', () => {
    expect(textsPicked(['Assembly'], ['Assembly', 'Machining'])).toEqual(['Assembly']);
  });
});

describe('readTexts and writeTexts', () => {
  it('should be off when the key is missing', () => {
    expect(readTexts(new URLSearchParams(''), 'team')).toBeNull();
  });

  it('should read none when the key has a single empty value', () => {
    expect(readTexts(new URLSearchParams('team='), 'team')).toEqual([]);
  });

  it('should read back the same texts, commas included, when given what was written', () => {
    for (const picked of [null, [], ['Day shift', 'Night, weekends']]) {
      const params = new URLSearchParams();
      writeTexts(params, 'team', picked);
      expect(readTexts(params, 'team')).toEqual(picked);
    }
  });
});
