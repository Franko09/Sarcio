import { describe, expect, it } from 'vitest';
import { userLimits, validateUser } from '../../../src/features/users/rules';
import type { UserValues } from '../../../src/features/users/types';

const valid: UserValues = {
  name: 'Dana Roy',
  roleId: '7d1f4e2a-1c3b-4a5e-9f00-000000000004',
  email: '',
  phone: '',
  team: '',
};

describe('validateUser', () => {
  it('should return no errors when only the required values are given', () => {
    expect(validateUser(valid)).toEqual({});
  });

  it('should require name and role when they are missing', () => {
    expect(validateUser({ ...valid, name: '  ', roleId: '' })).toEqual({
      name: ['Name is required.'],
      roleId: ['Choose a role.'],
    });
  });

  it('should accept an email with surrounding spaces when it looks like an email', () => {
    expect(validateUser({ ...valid, email: ' dana.roy@sarcio.example ' })).toEqual({});
  });

  it.each([
    'dana.roy+maint@sarcio.example',
    "o'brien@example.co",
    'DANA@Sarcio.Example',
    'dana_roy@sub-domain.example.ca',
  ])('should accept the email when it is well formed: %s', (email) => {
    expect(validateUser({ ...valid, email })).toEqual({});
  });

  it.each([
    'dana@example',
    '@example.com',
    'dana roy@example.com',
    'dana@@example.com',
    'sophie.roy@sarcio..example',
    '.dana@example.com',
    'dana.@example.com',
    'dana..roy@example.com',
    'dana@-example.com',
    'dana@example-.com',
    'dana@example.c',
    'dana@example.123',
    'dana@example.com.',
    'dana@.example.com',
    'dana@exa_mple.com',
    'éric@example.com',
  ])('should refuse the email when it does not look like one: %s', (email) => {
    expect(validateUser({ ...valid, email })).toEqual({ email: ['Enter an email like name@example.com.'] });
  });

  it('should refuse values when they are too long', () => {
    expect(
      validateUser({
        ...valid,
        name: 'n'.repeat(userLimits.name + 1),
        email: `${'e'.repeat(userLimits.email - 11)}@example.com`,
        phone: 'p'.repeat(userLimits.phone + 1),
        team: 't'.repeat(userLimits.team + 1),
      }),
    ).toEqual({
      name: ["Name can't be longer than 100 characters."],
      email: ["Email can't be longer than 254 characters."],
      phone: ["Phone can't be longer than 30 characters."],
      team: ["Team can't be longer than 50 characters."],
    });
  });

  it('should accept values when they are exactly at the limits', () => {
    expect(
      validateUser({
        ...valid,
        name: 'n'.repeat(userLimits.name),
        email: `${'e'.repeat(userLimits.email - 12)}@example.com`,
        phone: 'p'.repeat(userLimits.phone),
        team: 't'.repeat(userLimits.team),
      }),
    ).toEqual({});
  });
});
