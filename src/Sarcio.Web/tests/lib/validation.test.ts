import { describe, expect, it } from 'vitest';
import { required, tooLong, withoutPasses } from '../../src/lib/validation';

describe('withoutPasses', () => {
  it('should keep only fields with a message, as one-message lists, when some passed', () => {
    expect(withoutPasses({ title: 'Title is required.', machine: undefined })).toEqual({
      title: ['Title is required.'],
    });
  });
});

describe('required', () => {
  it('should say the field is required when it is blank or spaces', () => {
    expect(required('  ', 10, 'Name')).toBe('Name is required.');
  });

  it('should pass when the text fits after trimming', () => {
    expect(required(' abc ', 3, 'Name')).toBeUndefined();
  });

  it('should say it is too long when the trimmed text is over the limit', () => {
    expect(required('abcd', 3, 'Name')).toBe("Name can't be longer than 3 characters.");
  });
});

describe('tooLong', () => {
  it('should pass when the text is blank', () => {
    expect(tooLong('', 3, 'Notes')).toBeUndefined();
  });

  it('should ignore surrounding spaces when it measures the text', () => {
    expect(tooLong('  abc  ', 3, 'Notes')).toBeUndefined();
    expect(tooLong('abcd', 3, 'Notes')).toBe("Notes can't be longer than 3 characters.");
  });
});
