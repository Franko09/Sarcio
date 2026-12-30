import { getJson, postJson } from '../../lib/api';
import type { CodeValues, CurrentUser, MfaSetup, MfaStatus, SetupLink, SignInResult, SignInValues } from './types';

/** Who is signed in. Fails with a 401 ApiError when nobody is. */
export function fetchCurrentUser(signal?: AbortSignal): Promise<CurrentUser> {
  return getJson<CurrentUser>('/api/account', signal);
}

/**
 * Opens a session, or answers that a code comes next for someone who uses MFA. Fails with a 400 ApiError:
 * per-field errors for a blank field, or code "sign-in-failed" with one message whatever the reason.
 */
export function signIn(values: SignInValues, signal?: AbortSignal): Promise<SignInResult> {
  return postJson<SignInResult>('/api/account/sign-in', { ...values, email: values.email.trim() }, signal);
}

/**
 * The code step after a right password. Fails with a 400 ApiError: code "sign-in-failed" for a wrong code,
 * or "code-step-expired" when the password must be entered again.
 */
export function signInWithCode(values: CodeValues, signal?: AbortSignal): Promise<SignInResult> {
  return postJson<SignInResult>('/api/account/sign-in/code', values, signal);
}

/** The signed-in user's MFA. */
export function fetchMfa(signal?: AbortSignal): Promise<MfaStatus> {
  return getJson<MfaStatus>('/api/account/mfa', signal);
}

/** A new authenticator key; MFA is on once a code from it is confirmed. Fails with a 409 ApiError if it's already on. */
export function startMfaSetup(signal?: AbortSignal): Promise<MfaSetup> {
  return postJson<MfaSetup>('/api/account/mfa/setup', {}, signal);
}

/** Turns MFA on with a code from the new key; returns the recovery codes. Fails with a 400 ApiError on "code". */
export async function confirmMfaSetup(code: string, signal?: AbortSignal): Promise<string[]> {
  return (await postJson<{ recoveryCodes: string[] }>('/api/account/mfa/confirm', { code }, signal)).recoveryCodes;
}

/** New recovery codes; the old ones stop working. */
export async function createRecoveryCodes(signal?: AbortSignal): Promise<string[]> {
  return (await postJson<{ recoveryCodes: string[] }>('/api/account/mfa/recovery-codes', {}, signal)).recoveryCodes;
}

/** Turns MFA off. Fails with a 409 ApiError, code "mfa-required", when the role requires it. */
export function turnOffMfa(signal?: AbortSignal): Promise<MfaStatus> {
  return postJson<MfaStatus>('/api/account/mfa/turn-off', {}, signal);
}

/** Ends the session. */
export function signOut(signal?: AbortSignal): Promise<void> {
  return postJson<void>('/api/account/sign-out', {}, signal);
}

/** Whom a setup link is for. Fails with a 409 ApiError, code "setup-link-invalid", when it no longer works. */
export function checkSetupLink(link: SetupLink, signal?: AbortSignal): Promise<CurrentUser> {
  return postJson<CurrentUser>('/api/account/setup-link', link, signal);
}

/**
 * Sets the password with a setup link and signs in. Fails with a 400 ApiError for a password the rules
 * refuse, or a 409, code "setup-link-invalid", when the link no longer works.
 */
export function setUpAccount(link: SetupLink, password: string, signal?: AbortSignal): Promise<CurrentUser> {
  return postJson<CurrentUser>('/api/account/setup', { ...link, password }, signal);
}
