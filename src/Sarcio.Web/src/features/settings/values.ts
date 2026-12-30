import type { SignInSettings, SignInSettingsValues } from './types';

/** The form's values for the saved settings. */
export function valuesOf(settings: SignInSettings): SignInSettingsValues {
  return { mfaRequirement: settings.mfaRequirement, mfaRoleIds: [...settings.mfaRoleIds] };
}
