import type { Permission } from '../roles/types';

/** Who is signed in. Matches the API's CurrentUserResponse. */
export interface CurrentUser {
  id: string;
  name: string;
  roleName: string;
  email: string | null;
  /** What their role allows; nothing while they must set up MFA first. */
  permissions: Permission[];
  /** Their role requires MFA and they haven't turned it on: they can only set it up until they do. */
  mfaSetupRequired: boolean;
}

/** How a sign-in went: signed in as `user`, or a code from their authenticator app comes next. Matches SignInResponse. */
export interface SignInResult {
  codeNeeded: boolean;
  user: CurrentUser | null;
}

/** What the code step of sign-in holds. */
export interface CodeValues {
  /** Six digits from the app, or a recovery code. */
  code: string;
  /** Skip the code on this browser for 30 days. */
  rememberDevice: boolean;
}

/** The signed-in user's MFA. Matches MfaResponse. */
export interface MfaStatus {
  isOn: boolean;
  /** Their role requires it, so it can't be turned off. */
  isRequired: boolean;
  recoveryCodesLeft: number;
}

/** What an authenticator app needs: the key to type, and the same as a link for the QR code. Matches MfaSetup. */
export interface MfaSetup {
  key: string;
  authenticatorUri: string;
}

/** What the sign-in form holds. */
export interface SignInValues {
  email: string;
  password: string;
  /** Keep the session after the browser closes. */
  keepSignedIn: boolean;
}

/** What the account setup form holds: the new password, typed twice. */
export interface SetupValues {
  password: string;
  confirmation: string;
}

/** The values of a setup link, from its address: `/setup?user=…&token=…`. */
export interface SetupLink {
  user: string;
  token: string;
}
