import { describe, expect, it } from 'vitest';
import { isAppCode, recoveryCodesText, validateCode, validateSetupCode } from '../../../src/features/accounts/mfaRules';

describe('isAppCode', () => {
  it('should be true when the code is six digits, spaces allowed', () => {
    expect(isAppCode('123456')).toBe(true);
    expect(isAppCode(' 123 456 ')).toBe(true);
  });

  it('should be false when the code looks like a recovery code or has another length', () => {
    expect(isAppCode('ABCDE-12345')).toBe(false);
    expect(isAppCode('12345')).toBe(false);
    expect(isAppCode('1234567')).toBe(false);
  });
});

describe('validateCode', () => {
  it('should ask for the code when it is blank', () => {
    expect(validateCode({ code: '  ', rememberDevice: false })).toEqual({ code: ['Enter the code from your app.'] });
  });

  it('should accept a recovery code when one is entered', () => {
    expect(validateCode({ code: 'ABCDE-12345', rememberDevice: true })).toEqual({});
  });
});

describe('validateSetupCode', () => {
  it('should ask for the code when it is blank', () => {
    expect(validateSetupCode('')).toBe('Enter the code from your app.');
  });

  it('should ask for six digits when the code is something else', () => {
    expect(validateSetupCode('ABCDE-12345')).toBe('Enter the 6 digits your app shows.');
  });

  it('should pass when the code is six digits', () => {
    expect(validateSetupCode('123 456')).toBeUndefined();
  });
});

describe('recoveryCodesText', () => {
  it('should list every code under a heading naming the account', () => {
    const text = recoveryCodesText(['AAAAA-11111', 'BBBBB-22222'], 'dana@sarcio.example');

    expect(text.startsWith('Sarcio recovery codes for dana@sarcio.example\n')).toBe(true);
    expect(text).toContain('\nAAAAA-11111\nBBBBB-22222\n');
  });
});
