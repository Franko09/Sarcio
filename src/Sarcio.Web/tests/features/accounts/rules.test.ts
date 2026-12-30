import { describe, expect, it } from 'vitest';
import {
  isSetupLinkInvalid,
  passwordLimits,
  returnPath,
  validateSetup,
  validateSignIn,
} from '../../../src/features/accounts/rules';
import { ApiError } from '../../../src/lib/api';

describe('validateSignIn', () => {
  it('should ask for both fields when they are blank', () => {
    expect(validateSignIn({ email: '  ', password: '', keepSignedIn: false })).toEqual({
      email: ['Enter your email.'],
      password: ['Enter your password.'],
    });
  });

  it('should pass when both fields are filled', () => {
    expect(validateSignIn({ email: 'dana@sarcio.example', password: 'x', keepSignedIn: true })).toEqual({});
  });
});

describe('validateSetup', () => {
  const long = 'a'.repeat(passwordLimits.min);

  it('should ask for a password and its confirmation when both are blank', () => {
    expect(validateSetup({ password: '', confirmation: '' })).toEqual({
      password: ['Choose a password.'],
      confirmation: ['Type the password again.'],
    });
  });

  it('should refuse a password one character short of the minimum', () => {
    const short = 'a'.repeat(passwordLimits.min - 1);
    expect(validateSetup({ password: short, confirmation: short })).toEqual({
      password: [`Use at least ${passwordLimits.min} characters.`],
    });
  });

  it('should accept passwords at the minimum and maximum length', () => {
    const max = 'a'.repeat(passwordLimits.max);
    expect(validateSetup({ password: long, confirmation: long })).toEqual({});
    expect(validateSetup({ password: max, confirmation: max })).toEqual({});
  });

  it('should refuse a password one character past the maximum', () => {
    const tooLong = 'a'.repeat(passwordLimits.max + 1);
    expect(validateSetup({ password: tooLong, confirmation: tooLong })).toEqual({
      password: [`Use at most ${passwordLimits.max} characters.`],
    });
  });

  it('should refuse a confirmation when it differs from the password', () => {
    expect(validateSetup({ password: long, confirmation: `${long}b` })).toEqual({
      confirmation: ["The passwords don't match."],
    });
  });

  it('should accept any characters when the length is right', () => {
    const phrase = 'Pré-série ✓ & 100% "sûr"';
    expect(validateSetup({ password: phrase, confirmation: phrase })).toEqual({});
  });
});

describe('isSetupLinkInvalid', () => {
  it('should be true when the API refused the link', () => {
    expect(isSetupLinkInvalid(new ApiError(409, 'Expired.', { code: 'setup-link-invalid' }))).toBe(true);
  });

  it('should be false when another error happened', () => {
    expect(isSetupLinkInvalid(new ApiError(409, 'Changed.', { code: 'concurrency' }))).toBe(false);
    expect(isSetupLinkInvalid(new Error('Network down.'))).toBe(false);
  });
});

describe('returnPath', () => {
  it('should keep a path of the app when one was asked for', () => {
    expect(returnPath('/requests/1007?status=Open')).toBe('/requests/1007?status=Open');
  });

  it('should go to the requests when no page was asked for', () => {
    expect(returnPath(undefined)).toBe('/requests');
    expect(returnPath(['/users'])).toBe('/requests');
  });

  it('should go to the requests when the address leads to another site', () => {
    expect(returnPath('https://evil.example')).toBe('/requests');
    expect(returnPath('//evil.example')).toBe('/requests');
    expect(returnPath('/\\evil.example')).toBe('/requests');
  });
});
