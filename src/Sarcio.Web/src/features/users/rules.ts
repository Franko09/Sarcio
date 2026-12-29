import type { FieldErrors } from '../../lib/api';
import { required, tooLong, withoutPasses } from '../../lib/validation';
import type { UserValues } from './types';

/** Length limits for user text. Keep in step with the constants in User.cs. */
export const userLimits = { name: 100, email: 254, phone: 30, team: 50 } as const;

/** Something@something.something with no spaces, as in User.cs: catches typos, not a full check. */
const emailPattern = /^[^@\s]+@[^@\s]+\.[^@\s]+$/;

/** Checks the user form with the same messages as the API. Whether the email is free is the API's to say. */
export function validateUser(user: UserValues): FieldErrors {
  return withoutPasses({
    name: required(user.name, userLimits.name, 'Name'),
    role: user.role ? undefined : 'Choose a role.',
    email: emailProblem(user.email),
    phone: tooLong(user.phone, userLimits.phone, 'Phone'),
    team: tooLong(user.team, userLimits.team, 'Team'),
  });
}

function emailProblem(email: string): string | undefined {
  const text = email.trim();
  if (!text) return undefined;
  return tooLong(text, userLimits.email, 'Email') ?? (emailPattern.test(text) ? undefined : 'Enter an email like name@example.com.');
}
