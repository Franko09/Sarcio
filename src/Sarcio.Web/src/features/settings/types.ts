/** Who must use MFA to sign in with a password. Matches the API's MfaRequirement. */
export const mfaRequirements = ['Nobody', 'Everyone', 'ChosenRoles'] as const;
export type MfaRequirement = (typeof mfaRequirements)[number];

/** How people sign in, for the whole app. Matches the API's SignInSettingsResponse. */
export interface SignInSettings {
  mfaRequirement: MfaRequirement;
  /** The roles whose people must use MFA, when the requirement is ChosenRoles. */
  mfaRoleIds: string[];
  version: string;
}

/** What the sign-in settings form holds. */
export interface SignInSettingsValues {
  mfaRequirement: MfaRequirement;
  mfaRoleIds: string[];
}
