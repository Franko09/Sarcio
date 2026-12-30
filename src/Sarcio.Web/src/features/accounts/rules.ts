import { ApiError } from '../../lib/api';
import type { FieldErrors } from '../../lib/api';
import { withoutPasses } from '../../lib/validation';
import type { SetupValues, SignInValues } from './types';

/** Password length limits. Keep in step with SignInRules.cs. */
export const passwordLimits = { min: 12, max: 128 } as const;

/** Checks the sign-in form with the same messages as the API. */
export function validateSignIn(values: SignInValues): FieldErrors {
  return withoutPasses({
    email: values.email.trim() ? undefined : 'Enter your email.',
    password: values.password ? undefined : 'Enter your password.',
  });
}

/** Checks the new password, with the same messages as the API, and that it was typed the same twice. */
export function validateSetup(values: SetupValues): FieldErrors {
  return withoutPasses({
    password: passwordProblem(values.password),
    confirmation: !values.confirmation
      ? 'Type the password again.'
      : values.confirmation !== values.password
        ? "The passwords don't match."
        : undefined,
  });
}

/** True when the API refused a setup link because it expired, was used, or was replaced by a newer one. */
export function isSetupLinkInvalid(error: unknown): boolean {
  return error instanceof ApiError && error.code === 'setup-link-invalid';
}

/**
 * Where to go after signing in: the page asked for, if it is one of the app's own (a path starting with
 * a single "/"), else the requests. Anything else could send someone to another site.
 */
export function returnPath(value: unknown): string {
  return typeof value === 'string' && value.startsWith('/') && !value.startsWith('//') && !value.startsWith('/\\')
    ? value
    : '/requests';
}

function passwordProblem(password: string): string | undefined {
  if (!password) return 'Choose a password.';
  if (password.length < passwordLimits.min) return `Use at least ${passwordLimits.min} characters.`;
  if (password.length > passwordLimits.max) return `Use at most ${passwordLimits.max} characters.`;
  return undefined;
}
