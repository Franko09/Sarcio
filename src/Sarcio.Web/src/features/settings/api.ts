import { getJson, putJson } from '../../lib/api';
import type { SignInSettings, SignInSettingsValues } from './types';

export function fetchSignInSettings(signal?: AbortSignal): Promise<SignInSettings> {
  return getJson<SignInSettings>('/api/settings/sign-in', signal);
}

/** Saves the settings. Fails with a 400 ApiError for values the rules refuse, or a 409 if someone saved first. */
export function updateSignInSettings(
  values: SignInSettingsValues,
  version: string,
  signal?: AbortSignal,
): Promise<SignInSettings> {
  return putJson<SignInSettings>('/api/settings/sign-in', { ...values, version }, signal);
}
