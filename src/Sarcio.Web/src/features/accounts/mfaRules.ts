import { ApiError } from '../../lib/api';
import type { FieldErrors } from '../../lib/api';
import { withoutPasses } from '../../lib/validation';
import type { CodeValues } from './types';

/** MFA's numbers. Keep in step with MfaRules.cs. */
export const mfaLimits = { recoveryCodes: 10, rememberDays: 30, codeLength: 6 } as const;

/** Whether `code` looks like a code from the app (six digits, spaces allowed) rather than a recovery code. */
export function isAppCode(code: string): boolean {
  return /^\d{6}$/.test(code.replace(/\s/g, ''));
}

/** Checks the sign-in code step: any code, from the app or a recovery code. */
export function validateCode(values: CodeValues): FieldErrors {
  return withoutPasses({ code: values.code.trim() ? undefined : 'Enter the code from your app.' });
}

/** Checks the code that confirms MFA setup: it must come from the app. Same messages as the API. */
export function validateSetupCode(code: string): string | undefined {
  if (!code.trim()) return 'Enter the code from your app.';
  if (!isAppCode(code)) return `Enter the ${mfaLimits.codeLength} digits your app shows.`;
  return undefined;
}

/** True when the code step took too long, or the page was opened without a password first. */
export function isCodeStepExpired(error: unknown): boolean {
  return error instanceof ApiError && error.code === 'code-step-expired';
}

/** The recovery codes as a text file to keep, with what they are for. */
export function recoveryCodesText(codes: readonly string[], account: string): string {
  return [
    `Sarcio recovery codes for ${account}`,
    'Each code signs you in once without your authenticator app. Keep them somewhere safe.',
    '',
    ...codes,
    '',
  ].join('\n');
}
