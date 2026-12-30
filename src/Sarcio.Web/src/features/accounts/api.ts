import { getJson, postJson } from '../../lib/api';
import type { CurrentUser, SetupLink, SignInValues } from './types';

/** Who is signed in. Fails with a 401 ApiError when nobody is. */
export function fetchCurrentUser(signal?: AbortSignal): Promise<CurrentUser> {
  return getJson<CurrentUser>('/api/account', signal);
}

/**
 * Opens a session. Fails with a 400 ApiError: per-field errors for a blank field, or code "sign-in-failed"
 * with one message whatever the reason.
 */
export function signIn(values: SignInValues, signal?: AbortSignal): Promise<CurrentUser> {
  return postJson<CurrentUser>('/api/account/sign-in', { ...values, email: values.email.trim() }, signal);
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
